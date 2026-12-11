extends CharacterBody3D

const SPEED := 5.2
const SPRINT_SPEED := 8.0
const JUMP_VELOCITY := 5.0
const LOOK_SENSITIVITY := 0.006

var gravity: float = ProjectSettings.get_setting("physics/3d/default_gravity")
var yaw := 0.0
var pitch := -0.12
var move_touch := -1
var look_touch := -1
var move_origin := Vector2.ZERO
var move_vector := Vector2.ZERO
var camera_pivot: Node3D
var camera: Camera3D
var camera_distance := 5.2
var visual: Node3D
var drop_active := false
var parachute_deployed := false
var drop_elapsed := 0.0
var landing_effect_played := false
var parachute_visual: Node3D
var left_arm: Node3D
var right_arm: Node3D
var left_leg: Node3D
var right_leg: Node3D
var animation_clock := 0.0
var landing_audio: AudioStreamPlayer3D
var landing_pose_timer := 0.0
var animation_player: AnimationPlayer
var current_motion := ""
var mobile_sprint_enabled := false
var material_cache: Dictionary = {}

func _ready() -> void:
	_build_body()
	_build_animation_system()
	_build_camera()
	_build_collision()
	_build_landing_audio()


func _build_animation_system() -> void:
	animation_player = AnimationPlayer.new()
	animation_player.name = "SoldierAnimationPlayer"
	animation_player.root_node = NodePath("..")
	add_child(animation_player)
	var library := AnimationLibrary.new()
	var definitions := {
		"idle": [1.6, [Vector3(0.02, 0, 0), Vector3(-0.02, 0, 0), Vector3(0.02, 0, 0), Vector3(-0.02, 0, 0)]],
		"walk": [0.8, [Vector3(0.45, 0, 0), Vector3(-0.45, 0, 0), Vector3(-0.45, 0, 0), Vector3(0.45, 0, 0)]],
		"run": [0.52, [Vector3(0.8, 0, 0), Vector3(-0.8, 0, 0), Vector3(-0.8, 0, 0), Vector3(0.8, 0, 0)]],
		"freefall": [1.0, [Vector3(-0.95, 0, -0.18), Vector3(-0.85, 0, 0.18), Vector3(0.3, 0, 0.12), Vector3(-0.3, 0, -0.12)]],
		"parachute": [1.2, [Vector3(-1.15, 0, -0.12), Vector3(-1.05, 0, 0.12), Vector3(0.18, 0, 0.08), Vector3(-0.18, 0, -0.08)]],
		"landing": [0.42, [Vector3(-0.35, 0, 0), Vector3(-0.35, 0, 0), Vector3(-0.35, 0, 0), Vector3(-0.35, 0, 0)]]
	}
	for motion_name in definitions:
		var data: Array = definitions[motion_name]
		var duration: float = data[0]
		var arm_keys: Array = data[1]
		var anim := Animation.new()
		anim.length = duration
		anim.loop_mode = Animation.LOOP_LINEAR if motion_name in ["idle", "walk", "run", "freefall", "parachute"] else Animation.LOOP_NONE
		for node_name in ["LeftArmPivot", "RightArmPivot", "LeftLegPivot", "RightLegPivot"]:
			var track := anim.add_track(Animation.TYPE_VALUE)
			anim.track_set_path(track, NodePath("SoldierVisual/" + node_name + ":rotation"))
			anim.value_track_set_update_mode(track, Animation.UPDATE_CONTINUOUS)
			for key_index in range(4):
				var value: Vector3 = arm_keys[key_index]
				if node_name == "RightArmPivot" or node_name == "RightLegPivot":
					value.x = -value.x
				if node_name == "LeftLegPivot" or node_name == "RightLegPivot":
					value.x *= -1.0
				anim.track_insert_key(track, duration * float(key_index) / 4.0, value)
		library.add_animation(motion_name, anim)
	animation_player.add_animation_library("", library)

func _set_motion(motion_name: String) -> void:
	if animation_player == null or current_motion == motion_name:
		return
	current_motion = motion_name
	animation_player.play(motion_name, 0.12)

func _build_collision() -> void:
	var shape := CapsuleShape3D.new()
	shape.radius = 0.38
	shape.height = 1.8
	var collider := CollisionShape3D.new()
	collider.shape = shape
	collider.position.y = 0.9
	add_child(collider)

func _mat(color: Color) -> StandardMaterial3D:
	var key := color.to_html(true)
	if material_cache.has(key):
		return material_cache[key]
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.roughness = 0.85
	material_cache[key] = m
	return m

func _part(parent: Node3D, name: String, size: Vector3, pos: Vector3, color: Color) -> MeshInstance3D:
	var mesh := BoxMesh.new()
	mesh.size = size
	var node := MeshInstance3D.new()
	node.name = name
	node.mesh = mesh
	node.position = pos
	node.material_override = _mat(color)
	parent.add_child(node)
	return node

func _ellipsoid_part(parent: Node3D, name: String, size: Vector3, pos: Vector3, color: Color) -> MeshInstance3D:
	var mesh := SphereMesh.new()
	mesh.radius = 0.5
	mesh.height = 1.0
	var node := MeshInstance3D.new()
	node.name = name
	node.mesh = mesh
	node.scale = size
	node.position = pos
	node.material_override = _mat(color)
	parent.add_child(node)
	return node


func _capsule_part(parent: Node3D, name: String, radius: float, height: float, pos: Vector3, color: Color) -> MeshInstance3D:
	var mesh := CapsuleMesh.new()
	mesh.radius = radius
	mesh.height = height
	var node := MeshInstance3D.new()
	node.name = name
	node.mesh = mesh
	node.position = pos
	node.material_override = _mat(color)
	parent.add_child(node)
	return node


func _build_body() -> void:
	visual = Node3D.new()
	visual.name = "SoldierVisual"
	add_child(visual)
	var dark := Color(0.045, 0.052, 0.048)
	var cloth := Color(0.16, 0.18, 0.15)
	var cloth_light := Color(0.22, 0.23, 0.18)
	var gear := Color(0.20, 0.22, 0.18)
	var fabric := Color(0.29, 0.28, 0.22)

	# Silhueta anatômica arredondada, mantendo pivôs compatíveis com as animações.
	_ellipsoid_part(visual, "Torso", Vector3(0.72, 0.88, 0.43), Vector3(0, 1.20, 0), cloth)
	_ellipsoid_part(visual, "ChestRig", Vector3(0.78, 0.61, 0.46), Vector3(0, 1.29, -0.035), gear)
	_ellipsoid_part(visual, "UpperChestPanel", Vector3(0.56, 0.26, 0.045), Vector3(0, 1.48, -0.265), cloth_light)
	_ellipsoid_part(visual, "Neck", Vector3(0.20, 0.20, 0.20), Vector3(0, 1.72, 0), dark)
	_ellipsoid_part(visual, "Head", Vector3(0.34, 0.43, 0.31), Vector3(0, 1.91, -0.015), Color(0.30, 0.25, 0.19))
	_ellipsoid_part(visual, "HelmetShell", Vector3(0.43, 0.27, 0.39), Vector3(0, 2.13, 0.015), cloth)
	_part(visual, "HelmetFrontRim", Vector3(0.48, 0.045, 0.12), Vector3(0, 2.04, -0.20), dark)
	_ellipsoid_part(visual, "FaceCover", Vector3(0.27, 0.19, 0.29), Vector3(0, 1.78, -0.16), dark)
	_part(visual, "EyeShade", Vector3(0.43, 0.075, 0.045), Vector3(0, 1.96, -0.292), dark)

	# Colete com bolsos, fivelas e alças em volumes separados.
	for side in [-1.0, 1.0]:
		_ellipsoid_part(visual, "ShoulderArmor", Vector3(0.25, 0.20, 0.28), Vector3(side * 0.43, 1.48, 0), gear)
		_part(visual, "ChestPouch", Vector3(0.20, 0.22, 0.13), Vector3(side * 0.22, 1.20, -0.275), cloth_light)
		_part(visual, "WaistPouch", Vector3(0.18, 0.19, 0.14), Vector3(side * 0.30, 0.91, -0.20), gear)
		_part(visual, "VestStrap", Vector3(0.075, 0.52, 0.06), Vector3(side * 0.31, 1.32, -0.25), fabric)
		_part(visual, "GloveCuff", Vector3(0.25, 0.10, 0.25), Vector3(side * 0.55, 0.70, 0), dark)

	# Mochila arredondada, bolsos laterais e correias.
	_ellipsoid_part(visual, "BackpackMain", Vector3(0.53, 0.65, 0.31), Vector3(0, 1.28, 0.31), dark)
	_part(visual, "BackpackTopFlap", Vector3(0.42, 0.16, 0.30), Vector3(0, 1.59, 0.30), gear)
	for side in [-1.0, 1.0]:
		_part(visual, "BackpackSidePouch", Vector3(0.15, 0.34, 0.25), Vector3(side * 0.30, 1.22, 0.29), gear)

	for side in [-1.0, 1.0]:
		var arm := Node3D.new()
		arm.name = "LeftArmPivot" if side < 0 else "RightArmPivot"
		arm.position = Vector3(side * 0.53, 1.40, 0)
		visual.add_child(arm)
		_capsule_part(arm, "UpperArm", 0.135, 0.53, Vector3(0, -0.27, 0), cloth)
		_ellipsoid_part(arm, "ElbowPad", Vector3(0.17, 0.16, 0.18), Vector3(0, -0.48, -0.015), gear)
		_capsule_part(arm, "Forearm", 0.115, 0.43, Vector3(0, -0.68, -0.01), cloth_light)
		_ellipsoid_part(arm, "Glove", Vector3(0.15, 0.17, 0.15), Vector3(0, -0.91, -0.025), dark)

		var leg := Node3D.new()
		leg.name = "LeftLegPivot" if side < 0 else "RightLegPivot"
		leg.position = Vector3(side * 0.21, 0.83, 0)
		visual.add_child(leg)
		_capsule_part(leg, "Thigh", 0.17, 0.62, Vector3(0, -0.30, 0), cloth)
		_ellipsoid_part(leg, "KneePad", Vector3(0.22, 0.20, 0.23), Vector3(0, -0.55, -0.10), gear)
		_capsule_part(leg, "LowerLeg", 0.13, 0.43, Vector3(0, -0.76, 0.01), cloth_light)
		_part(leg, "Boot", Vector3(0.29, 0.19, 0.43), Vector3(0, -1.00, -0.075), dark)
		_part(leg, "BootSole", Vector3(0.30, 0.055, 0.44), Vector3(0, -1.105, -0.075), Color(0.025, 0.028, 0.025))
		if side < 0:
			left_arm = arm
			left_leg = leg
		else:
			right_arm = arm
			right_leg = leg

func _build_camera() -> void:
	camera_pivot = Node3D.new()
	camera_pivot.position = Vector3(0, 1.65, 0)
	add_child(camera_pivot)
	camera = Camera3D.new()
	camera.position = Vector3(0, 1.1, 5.2)
	camera.current = true
	camera_pivot.add_child(camera)
	camera_pivot.rotation.y = yaw
	camera_pivot.rotation.x = pitch

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventScreenTouch:
		if event.pressed:
			if event.position.x < get_viewport().get_visible_rect().size.x * 0.48 and move_touch == -1:
				move_touch = event.index
				move_origin = event.position
				move_vector = Vector2.ZERO
			elif look_touch == -1:
				look_touch = event.index
				if event.position.x > get_viewport().get_visible_rect().size.x * 0.82 and event.position.y > get_viewport().get_visible_rect().size.y * 0.72:
					if is_on_floor():
						velocity.y = JUMP_VELOCITY
		else:
			if event.index == move_touch:
				move_touch = -1
				move_vector = Vector2.ZERO
			if event.index == look_touch:
				look_touch = -1
	elif event is InputEventScreenDrag:
		if event.index == move_touch:
			move_vector = (event.position - move_origin) / 75.0
			move_vector = move_vector.limit_length(1.0)
		elif event.index == look_touch:
			yaw -= event.relative.x * LOOK_SENSITIVITY
			pitch = clamp(pitch - event.relative.y * LOOK_SENSITIVITY, -0.75, 0.35)
			camera_pivot.rotation = Vector3(pitch, yaw, 0)
	elif event is InputEventKey and event.pressed:
		if event.keycode == KEY_SPACE and is_on_floor():
			velocity.y = JUMP_VELOCITY
		elif event.keycode == KEY_F:
			_try_break_window()
	elif event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_LEFT:
		_try_break_window()

func mobile_set_sprint(enabled: bool) -> void:
	mobile_sprint_enabled = enabled

func mobile_jump() -> void:
	if is_on_floor():
		velocity.y = JUMP_VELOCITY

func mobile_break_window() -> void:
	_try_break_window()

func mobile_start_drop() -> void:
	if drop_active:
		return
	drop_active = true
	parachute_deployed = false
	drop_elapsed = 0.0
	landing_effect_played = false
	if global_position.y < 20.0:
		global_position.y = 32.0
	velocity = Vector3(0, -18.0, 0)
	if parachute_visual != null:
		parachute_visual.queue_free()
		parachute_visual = null

func mobile_deploy_parachute() -> void:
	if not drop_active or parachute_deployed:
		return
	parachute_deployed = true
	velocity.y = -5.0
	_build_parachute()

func _build_parachute() -> void:
	parachute_visual = Node3D.new()
	parachute_visual.name = "ParachuteVisual"
	parachute_visual.position = Vector3(0, 3.4, 0)
	visual.add_child(parachute_visual)
	var canopy := MeshInstance3D.new()
	var canopy_mesh := SphereMesh.new()
	canopy_mesh.radius = 2.1
	canopy_mesh.height = 1.15
	canopy.mesh = canopy_mesh
	canopy.scale = Vector3(0.12, 0.08, 0.12)
	var fabric := StandardMaterial3D.new()
	fabric.albedo_color = Color(0.72, 0.18, 0.10)
	fabric.roughness = 0.8
	canopy.material_override = fabric
	parachute_visual.add_child(canopy)
	var canopy_tween := create_tween()
	canopy_tween.tween_property(canopy, "scale", Vector3(1.0, 0.48, 0.72), 0.65).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
	for side in [-1.0, 1.0]:
		for cord_index in range(3):
			var line := MeshInstance3D.new()
			var line_mesh := CylinderMesh.new()
			line_mesh.top_radius = 0.012
			line_mesh.bottom_radius = 0.012
			line_mesh.height = 2.6
			line.mesh = line_mesh
			line.position = Vector3(side * (0.35 + float(cord_index) * 0.32), -1.25, (float(cord_index) - 1.0) * 0.38)
			line.rotation.z = side * 0.22
			line.material_override = _mat(Color(0.82, 0.80, 0.72))
			parachute_visual.add_child(line)

func _landing_effect() -> void:
	if landing_effect_played:
		return
	landing_effect_played = true
	var particles := GPUParticles3D.new()
	particles.name = "LandingDust"
	particles.position = Vector3(0, 0.15, 0)
	particles.amount = 24
	particles.lifetime = 0.7
	particles.one_shot = true
	particles.explosiveness = 0.9
	var particle_mesh := SphereMesh.new()
	particle_mesh.radius = 0.09
	particle_mesh.height = 0.18
	particles.draw_pass_1 = particle_mesh
	var process := ParticleProcessMaterial.new()
	process.direction = Vector3(0, 1, 0)
	process.spread = 55.0
	process.initial_velocity_min = 1.0
	process.initial_velocity_max = 3.0
	process.gravity = Vector3(0, -3.0, 0)
	process.scale_min = 0.5
	process.scale_max = 1.5
	process.color = Color(0.55, 0.49, 0.37, 0.65)
	particles.process_material = process
	add_child(particles)
	particles.emitting = true
	if landing_audio != null:
		landing_audio.play()

func _build_landing_audio() -> void:
	landing_audio = AudioStreamPlayer3D.new()
	landing_audio.name = "LandingSound"
	landing_audio.volume_db = -5.0
	var stream := AudioStreamWAV.new()
	stream.format = AudioStreamWAV.FORMAT_8_BITS
	stream.mix_rate = 22050
	stream.stereo = false
	var samples := PackedByteArray()
	for i in range(6600):
		var t := float(i) / 22050.0
		var envelope := exp(-t * 10.0)
		var wave := sin(TAU * (72.0 - 22.0 * t) * t) * envelope
		var noise := sin(float(i) * 12.9898) * 0.12 * envelope
		samples.append(clampi(int(128.0 + (wave + noise) * 95.0), 0, 255))
	stream.data = samples
	landing_audio.stream = stream
	add_child(landing_audio)

func _try_break_window() -> void:
	if camera == null:
		return
	var from := camera.global_position
	var to := from + (-camera.global_basis.z * 3.0)
	var query := PhysicsRayQueryParameters3D.create(from, to)
	query.exclude = [get_rid()]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	if hit.is_empty():
		return
	var target: Object = hit.get("collider")
	if target != null and target.has_method("break_window"):
		target.break_window()

func _update_camera_collision(delta: float) -> void:
	if camera == null or camera_pivot == null:
		return
	var target_distance := camera_distance
	var ray_start := camera_pivot.global_position
	var ray_end := camera.global_position
	var query := PhysicsRayQueryParameters3D.create(ray_start, ray_end)
	query.exclude = [get_rid()]
	var hit := get_world_3d().direct_space_state.intersect_ray(query)
	if not hit.is_empty():
		var hit_position: Vector3 = hit["position"]
		target_distance = clampf(ray_start.distance_to(hit_position) - 0.22, 0.65, camera_distance)
	camera.position.z = move_toward(camera.position.z, target_distance, delta * 18.0)


func _physics_process(delta: float) -> void:
	animation_clock += delta
	if drop_active and not is_on_floor():
		drop_elapsed += delta
		if parachute_deployed:
			velocity.y = maxf(velocity.y - gravity * delta * 0.12, -5.0)
		else:
			velocity.y = maxf(velocity.y - gravity * delta, -22.0)
	elif not is_on_floor():
		velocity.y -= gravity * delta
	var input := Vector2.ZERO
	input.x = Input.get_action_strength("ui_right") - Input.get_action_strength("ui_left")
	input.y = Input.get_action_strength("ui_down") - Input.get_action_strength("ui_up")
	if move_vector.length() > 0.05:
		input = move_vector
	input = input.limit_length(1.0)
	var forward := -camera_pivot.global_basis.z
	var right := camera_pivot.global_basis.x
	var direction := (right * input.x + forward * -input.y).normalized()
	var speed := SPRINT_SPEED if (Input.is_key_pressed(KEY_SHIFT) or mobile_sprint_enabled) else SPEED
	velocity.x = direction.x * speed
	velocity.z = direction.z * speed
	if direction.length() > 0.1:
		visual.rotation.y = lerp_angle(visual.rotation.y, atan2(-direction.x, -direction.z), delta * 10.0)
	move_and_slide()
	_update_camera_collision(delta)
	landing_pose_timer = maxf(landing_pose_timer - delta, 0.0)
	var move_amount := Vector2(velocity.x, velocity.z).length()
	if landing_pose_timer > 0.0:
		_set_motion("landing")
	elif drop_active and not parachute_deployed:
		_set_motion("freefall")
	elif parachute_deployed:
		_set_motion("parachute")
	elif move_amount > SPRINT_SPEED * 0.72:
		_set_motion("run")
	elif move_amount > 0.5:
		_set_motion("walk")
	else:
		_set_motion("idle")
	if parachute_visual != null:
		parachute_visual.rotation.z = sin(animation_clock * 1.7) * 0.09
		parachute_visual.rotation.x = cos(animation_clock * 1.2) * 0.06
	if drop_active and is_on_floor():
		_landing_effect()
		landing_pose_timer = 0.42
		drop_active = false
		parachute_deployed = false
		if parachute_visual != null:
			parachute_visual.queue_free()
			parachute_visual = null
