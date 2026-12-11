extends Node3D

var player_controller: CharacterBody3D
var transport_plane: Node3D
var plane_propellers: Array[Node3D] = []
var plane_clock := 0.0
var sprint_enabled := false
var status_label: Label
var drop_button_ref: Button
var parachute_button_ref: Button
var material_cache: Dictionary = {}

func _ready() -> void:
	_build_environment()
	_build_transport_plane()
	_build_player()
	_build_hud()

func _material(color: Color, roughness := 0.9) -> StandardMaterial3D:
	var key := color.to_html(true) + "_" + str(roughness)
	if material_cache.has(key):
		return material_cache[key]
	var mat := StandardMaterial3D.new()
	mat.albedo_color = color
	mat.roughness = roughness
	material_cache[key] = mat
	return mat

func _box(parent: Node3D, name: String, size: Vector3, pos: Vector3, color: Color) -> MeshInstance3D:
	var body := StaticBody3D.new()
	body.name = name + "Body"
	body.position = pos
	parent.add_child(body)
	var shape := CollisionShape3D.new()
	var box_shape := BoxShape3D.new()
	box_shape.size = size
	shape.shape = box_shape
	body.add_child(shape)
	var mesh := BoxMesh.new()
	mesh.size = size
	var item := MeshInstance3D.new()
	item.name = name
	item.mesh = mesh
	item.material_override = _material(color)
	body.add_child(item)
	return item

func _detail(parent: Node3D, name: String, size: Vector3, pos: Vector3, color: Color) -> MeshInstance3D:
	var mesh := BoxMesh.new()
	mesh.size = size
	var item := MeshInstance3D.new()
	item.name = name
	item.mesh = mesh
	item.position = pos
	item.material_override = _material(color)
	parent.add_child(item)
	return item

func _breakable_window(parent: Node3D, pos: Vector3) -> void:
	var pane := StaticBody3D.new()
	pane.name = "BreakableWindow"
	pane.position = pos
	pane.set_script(load("res://Scripts/breakable_window.gd"))
	parent.add_child(pane)
	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = Vector3(0.95, 1.0, 0.12)
	collision.shape = shape
	pane.add_child(collision)
	var glass := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = Vector3(0.95, 1.0, 0.06)
	glass.mesh = mesh
	var glass_material := StandardMaterial3D.new()
	glass_material.albedo_color = Color(0.30, 0.43, 0.46, 0.38)
	glass_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	glass_material.roughness = 0.18
	glass_material.metallic = 0.08
	glass.material_override = glass_material
	pane.add_child(glass)
	var frame_material := _material(Color(0.30, 0.29, 0.25))
	for side in [-1.0, 1.0]:
		var vertical_frame := MeshInstance3D.new()
		var vertical_mesh := BoxMesh.new()
		vertical_mesh.size = Vector3(0.08, 1.08, 0.10)
		vertical_frame.mesh = vertical_mesh
		vertical_frame.position.x = side * 0.54
		vertical_frame.material_override = frame_material
		pane.add_child(vertical_frame)
	var frame := MeshInstance3D.new()
	var frame_mesh := BoxMesh.new()
	frame_mesh.size = Vector3(1.08, 0.08, 0.10)
	frame.mesh = frame_mesh
	frame.position.y = 0.55
	frame.material_override = frame_material
	pane.add_child(frame)

func _building(center: Vector3, width: float, depth: float, height: float, wall_color: Color, roof_color: Color) -> void:
	var root := Node3D.new()
	root.name = "Building"
	root.position = center
	add_child(root)

	# Estrutura oca: piso, paredes laterais e fundo deixam o interior acessível.
	var wall := 0.32
	_box(root, "InteriorFloor", Vector3(width - 0.25, 0.22, depth - 0.25), Vector3(0, 0.12, 0), Color(0.25, 0.25, 0.22))
	_box(root, "BackWall", Vector3(width, height, wall), Vector3(0, height * 0.5, depth * 0.5), wall_color)
	_box(root, "LeftWall", Vector3(wall, height, depth), Vector3(-width * 0.5, height * 0.5, 0), wall_color)
	_box(root, "RightWall", Vector3(wall, height, depth), Vector3(width * 0.5, height * 0.5, 0), wall_color)

	var window_y := height * 0.62
	var window_width := 0.95
	var door_width := 1.0
	var count := int(width / 2.2)
	var window_positions: Array[float] = []
	for i in range(count):
		var x := -width * 0.5 + 1.1 + float(i) * 2.2
		if abs(x) > 1.0:
			window_positions.append(x)
			_breakable_window(root, Vector3(x, window_y, -depth * 0.5 - 0.04))
			_detail(root, "WindowSill", Vector3(1.12, 0.10, 0.10), Vector3(x, window_y - 0.55, -depth * 0.5 - 0.08), Color(0.30, 0.29, 0.25))

	# Faixa inferior e superior da fachada, preservando aberturas das janelas.
	var lower_height := maxf(0.35, window_y - 0.52)
	var side_width := (width - door_width) * 0.5
	_box(root, "FrontWallLowerLeft", Vector3(side_width, lower_height, wall), Vector3(-(door_width + side_width) * 0.5, lower_height * 0.5, -depth * 0.5), wall_color)
	_box(root, "FrontWallLowerRight", Vector3(side_width, lower_height, wall), Vector3((door_width + side_width) * 0.5, lower_height * 0.5, -depth * 0.5), wall_color)
	var upper_height := maxf(0.35, height - window_y - 0.52)
	_box(root, "FrontWallUpper", Vector3(width, upper_height, wall), Vector3(0, window_y + 0.52 + upper_height * 0.5, -depth * 0.5), wall_color)

	# Pilares estreitos entre as aberturas e nas extremidades da fachada.
	var openings: Array[float] = window_positions.duplicate()
	openings.append(0.0)
	openings.sort()
	var previous_edge := -width * 0.5
	for opening_x in openings:
		var opening_width := door_width if is_zero_approx(opening_x) else window_width
		var left_edge := opening_x - opening_width * 0.5
		var segment_width := left_edge - previous_edge
		if segment_width > 0.12:
			_box(root, "FrontWallPier", Vector3(segment_width, height, wall), Vector3(previous_edge + segment_width * 0.5, height * 0.5, -depth * 0.5), wall_color)
		previous_edge = opening_x + opening_width * 0.5
	var final_width := width * 0.5 - previous_edge
	if final_width > 0.12:
		_box(root, "FrontWallPier", Vector3(final_width, height, wall), Vector3(previous_edge + final_width * 0.5, height * 0.5, -depth * 0.5), wall_color)

	_box(root, "FlatRoof", Vector3(width + 0.35, 0.28, depth + 0.35), Vector3(0, height + 0.14, 0), roof_color)
	_roof_details(root, width, depth, height, roof_color)
	_facade_details(root, width, depth, height)

	# Porta e detalhes de fachada.
	_detail(root, "Door", Vector3(door_width, 2.1, 0.08), Vector3(0, 1.05, -depth * 0.5 - 0.06), Color(0.16, 0.14, 0.11))
	_detail(root, "DoorHandle", Vector3(0.06, 0.12, 0.06), Vector3(0.34, 1.05, -depth * 0.5 - 0.12), Color(0.62, 0.55, 0.36))
	_detail(root, "EntranceStep", Vector3(1.5, 0.18, 0.65), Vector3(0, 0.12, -depth * 0.5 - 0.38), Color(0.34, 0.33, 0.29))
	for floor_index in range(1, int(height / 3.0)):
		_detail(root, "ConcreteBand", Vector3(width + 0.08, 0.12, depth + 0.08), Vector3(0, float(floor_index) * 3.0, 0), Color(0.30, 0.29, 0.25))

	# Mobiliário simples para dar escala e vida ao interior.
	_detail(root, "InteriorTableTop", Vector3(1.8, 0.12, 0.9), Vector3(-width * 0.22, 0.95, 0.25), Color(0.20, 0.17, 0.13))
	for leg_x in [-0.72, 0.72]:
		for leg_z in [-0.32, 0.32]:
			_detail(root, "TableLeg", Vector3(0.10, 0.9, 0.10), Vector3(-width * 0.22 + leg_x, 0.48, 0.25 + leg_z), Color(0.15, 0.14, 0.12))
	_detail(root, "InteriorCabinet", Vector3(1.35, 1.35, 0.48), Vector3(width * 0.25, 0.78, depth * 0.20), Color(0.22, 0.23, 0.21))
	_detail(root, "CabinetTop", Vector3(1.48, 0.10, 0.55), Vector3(width * 0.25, 1.48, depth * 0.20), Color(0.34, 0.32, 0.27))

	# Prateleira de armazenamento e caixas no interior.
	var shelf_x := width * 0.36
	var shelf_z := depth * 0.24
	for shelf_y in [0.62, 1.28, 1.94]:
		_detail(root, "InteriorStorageShelf", Vector3(1.55, 0.09, 0.48), Vector3(shelf_x, shelf_y, shelf_z), Color(0.25, 0.23, 0.19))
	for support_x in [-0.70, 0.70]:
		_detail(root, "ShelfSupport", Vector3(0.08, 2.05, 0.08), Vector3(shelf_x + support_x, 1.05, shelf_z), Color(0.16, 0.17, 0.15))
	_detail(root, "StorageCrateA", Vector3(0.52, 0.48, 0.42), Vector3(shelf_x - 0.42, 0.91, shelf_z), Color(0.31, 0.27, 0.19))
	_detail(root, "StorageCrateB", Vector3(0.58, 0.42, 0.42), Vector3(shelf_x + 0.40, 1.49, shelf_z), Color(0.27, 0.25, 0.20))
	# Luminárias simples no teto para marcar os espaços internos.
	for light_x in [-width * 0.24, width * 0.24]:
		_detail(root, "InteriorCeilingLight", Vector3(0.72, 0.08, 0.34), Vector3(light_x, minf(height - 0.45, 2.9), 0.0), Color(0.62, 0.55, 0.36))

	# Quadro de avisos e papéis envelhecidos na parede do fundo.
	var board_z := depth * 0.5 - 0.22
	_detail(root, "InteriorNoticeBoard", Vector3(1.55, 0.92, 0.10), Vector3(-width * 0.22, 1.85, board_z), Color(0.20, 0.18, 0.14))
	_detail(root, "NoticePaperA", Vector3(0.34, 0.48, 0.025), Vector3(-width * 0.22 - 0.42, 1.86, board_z - 0.07), Color(0.66, 0.61, 0.47))
	_detail(root, "NoticePaperB", Vector3(0.38, 0.42, 0.025), Vector3(-width * 0.22, 1.82, board_z - 0.07), Color(0.58, 0.59, 0.52))
	_detail(root, "NoticePaperC", Vector3(0.30, 0.50, 0.025), Vector3(-width * 0.22 + 0.43, 1.84, board_z - 0.07), Color(0.69, 0.57, 0.43))



func _facade_details(parent: Node3D, width: float, depth: float, height: float) -> void:
	var trim_color := Color(0.24, 0.25, 0.23)
	var metal_color := Color(0.18, 0.20, 0.19)
	var window_y := height * 0.62
	var count := int(width / 2.2)
	for i in range(count):
		var x := -width * 0.5 + 1.1 + float(i) * 2.2
		if abs(x) > 1.0:
			# Pequenas unidades externas de ar-condicionado sob algumas janelas.
			if i % 2 == 0:
				_detail(parent, "FacadeACUnit", Vector3(0.78, 0.34, 0.38), Vector3(x, window_y - 0.92, -depth * 0.5 - 0.20), metal_color)
				_detail(parent, "ACVent", Vector3(0.54, 0.035, 0.025), Vector3(x, window_y - 0.90, -depth * 0.405), Color(0.08, 0.09, 0.085))
				_detail(parent, "ACVentLower", Vector3(0.54, 0.035, 0.025), Vector3(x, window_y - 1.00, -depth * 0.405), Color(0.08, 0.09, 0.085))

	# Tubos de drenagem nos cantos da fachada.
	for side in [-1.0, 1.0]:
		var pipe := MeshInstance3D.new()
		pipe.name = "FacadeDrainPipe"
		var pipe_mesh := CylinderMesh.new()
		pipe_mesh.top_radius = 0.045
		pipe_mesh.bottom_radius = 0.045
		pipe_mesh.height = height
		pipe.mesh = pipe_mesh
		pipe.position = Vector3(side * (width * 0.5 - 0.24), height * 0.5, -depth * 0.5 - 0.22)
		pipe.material_override = _material(metal_color, 0.72)
		parent.add_child(pipe)

	# Marquise simples sobre a entrada e luminárias decorativas.
	_detail(parent, "EntranceCanopy", Vector3(1.8, 0.14, 0.82), Vector3(0, 2.28, -depth * 0.5 - 0.40), trim_color)
	for side in [-1.0, 1.0]:
		_detail(parent, "EntranceWallLamp", Vector3(0.16, 0.32, 0.12), Vector3(side * 1.05, 2.0, -depth * 0.5 - 0.22), Color(0.55, 0.48, 0.31))

func _roof_details(parent: Node3D, width: float, depth: float, height: float, roof_color: Color) -> void:
	var roof_y := height + 0.32
	var metal := _material(Color(0.24, 0.26, 0.24), 0.68)
	var tank := MeshInstance3D.new()
	tank.name = "RoofWaterTank"
	var tank_mesh := CylinderMesh.new()
	tank_mesh.top_radius = 0.72
	tank_mesh.bottom_radius = 0.72
	tank_mesh.height = 1.45
	tank.mesh = tank_mesh
	tank.position = Vector3(width * 0.22, roof_y + 0.72, -depth * 0.18)
	tank.material_override = _material(Color(0.29, 0.32, 0.29), 0.58)
	parent.add_child(tank)

	var tank_base := _detail(parent, "TankBase", Vector3(1.65, 0.16, 1.65), Vector3(width * 0.22, roof_y + 0.08, -depth * 0.18), roof_color)
	var vent := _detail(parent, "RoofVent", Vector3(0.72, 0.62, 0.72), Vector3(-width * 0.25, roof_y + 0.31, depth * 0.20), Color(0.25, 0.27, 0.25))
	var vent_cap := _detail(parent, "RoofVentCap", Vector3(0.92, 0.12, 0.92), Vector3(-width * 0.25, roof_y + 0.68, depth * 0.20), Color(0.17, 0.19, 0.18))
	var antenna := MeshInstance3D.new()
	antenna.name = "RoofAntenna"
	var antenna_mesh := CylinderMesh.new()
	antenna_mesh.top_radius = 0.025
	antenna_mesh.bottom_radius = 0.04
	antenna_mesh.height = 1.8
	antenna.mesh = antenna_mesh
	antenna.position = Vector3(0, roof_y + 0.9, depth * 0.28)
	antenna.material_override = metal
	parent.add_child(antenna)


func _tree(pos: Vector3) -> void:
	var trunk := MeshInstance3D.new()
	var trunk_mesh := CylinderMesh.new()
	trunk_mesh.top_radius = 0.18
	trunk_mesh.bottom_radius = 0.25
	trunk_mesh.height = 2.2
	trunk.mesh = trunk_mesh
	trunk.position = pos + Vector3(0, 1.1, 0)
	trunk.material_override = _material(Color(0.20, 0.15, 0.10))
	add_child(trunk)
	var branch_material := _material(Color(0.17, 0.13, 0.09))
	for branch_side in [-1.0, 1.0]:
		var branch := MeshInstance3D.new()
		branch.name = "TreeBranch"
		var branch_mesh := CylinderMesh.new()
		branch_mesh.top_radius = 0.055
		branch_mesh.bottom_radius = 0.11
		branch_mesh.height = 1.35
		branch.mesh = branch_mesh
		branch.position = pos + Vector3(branch_side * 0.38, 1.95, 0)
		branch.rotation_degrees.z = branch_side * 32.0
		branch.material_override = branch_material
		add_child(branch)

	var leaf_material := _material(Color(0.12, 0.20, 0.11), 1.0)
	var crown_offsets := [
		Vector3(0, 2.75, 0),
		Vector3(-0.62, 2.55, 0.12),
		Vector3(0.58, 2.62, -0.16),
		Vector3(0.05, 3.05, 0.38)
	]
	var crown_sizes := [1.05, 0.78, 0.82, 0.72]
	for i in range(crown_offsets.size()):
		var crown := MeshInstance3D.new()
		crown.name = "TreeCanopyCluster"
		var crown_mesh := SphereMesh.new()
		crown_mesh.radius = crown_sizes[i]
		crown_mesh.height = crown_sizes[i] * 1.8
		crown.mesh = crown_mesh
		crown.position = pos + crown_offsets[i]
		crown.material_override = leaf_material
		add_child(crown)

func _street_lamp(pos: Vector3) -> void:
	var pole := MeshInstance3D.new()
	pole.name = "StreetLampPole"
	var pole_mesh := CylinderMesh.new()
	pole_mesh.top_radius = 0.07
	pole_mesh.bottom_radius = 0.11
	pole_mesh.height = 5.2
	pole.mesh = pole_mesh
	pole.position = pos + Vector3(0, 2.6, 0)
	pole.material_override = _material(Color(0.16, 0.18, 0.17), 0.72)
	add_child(pole)

	var arm := MeshInstance3D.new()
	arm.name = "StreetLampArm"
	var arm_mesh := BoxMesh.new()
	arm_mesh.size = Vector3(1.15, 0.10, 0.12)
	arm.mesh = arm_mesh
	arm.position = pos + Vector3(0.48, 5.05, 0)
	arm.material_override = pole.material_override
	add_child(arm)

	var housing := MeshInstance3D.new()
	housing.name = "StreetLampHousing"
	var housing_mesh := BoxMesh.new()
	housing_mesh.size = Vector3(0.48, 0.16, 0.32)
	housing.mesh = housing_mesh
	housing.position = pos + Vector3(0.95, 4.98, 0)
	housing.material_override = _material(Color(0.25, 0.27, 0.24), 0.55)
	add_child(housing)

	var lens := MeshInstance3D.new()
	lens.name = "StreetLampLens"
	var lens_mesh := BoxMesh.new()
	lens_mesh.size = Vector3(0.34, 0.035, 0.22)
	lens.mesh = lens_mesh
	lens.position = pos + Vector3(0.95, 4.88, 0)
	lens.material_override = _material(Color(0.72, 0.66, 0.43), 0.35)
	add_child(lens)



func _abandoned_car(pos: Vector3, rotation_y: float, paint_color: Color) -> void:
	var car := Node3D.new()
	car.name = "AbandonedCar"
	car.position = pos
	car.rotation_degrees.y = rotation_y
	add_child(car)
	_detail(car, "CarChassis", Vector3(2.15, 0.62, 4.35), Vector3(0, 0.72, 0), paint_color)
	_detail(car, "CarCabin", Vector3(1.78, 0.82, 2.15), Vector3(0, 1.40, -0.18), Color(0.19, 0.21, 0.20))
	_detail(car, "FrontGlass", Vector3(1.58, 0.58, 0.06), Vector3(0, 1.48, -1.28), Color(0.09, 0.15, 0.17))
	_detail(car, "RearGlass", Vector3(1.58, 0.52, 0.06), Vector3(0, 1.48, 0.92), Color(0.09, 0.14, 0.15))
	for side in [-1.0, 1.0]:
		_detail(car, "SideWindow", Vector3(0.05, 0.48, 0.88), Vector3(side * 0.91, 1.48, -0.20), Color(0.08, 0.13, 0.14))
		for axle_z in [-1.35, 1.35]:
			var wheel := MeshInstance3D.new()
			wheel.name = "Wheel"
			var wheel_mesh := CylinderMesh.new()
			wheel_mesh.top_radius = 0.39
			wheel_mesh.bottom_radius = 0.39
			wheel_mesh.height = 0.22
			wheel.mesh = wheel_mesh
			wheel.rotation_degrees.z = 90
			wheel.position = Vector3(side * 1.08, 0.42, axle_z)
			wheel.material_override = _material(Color(0.055, 0.06, 0.055), 0.98)
			car.add_child(wheel)
	_detail(car, "FrontBumper", Vector3(2.20, 0.18, 0.18), Vector3(0, 0.48, -2.18), Color(0.13, 0.14, 0.13))
	_detail(car, "RearBumper", Vector3(2.20, 0.18, 0.18), Vector3(0, 0.48, 2.18), Color(0.13, 0.14, 0.13))
	_detail(car, "HoodDamage", Vector3(0.75, 0.035, 0.48), Vector3(-0.42, 1.05, -1.55), Color(0.25, 0.22, 0.17))


func _debris_cluster(pos: Vector3, scale_factor: float) -> void:
	var debris := Node3D.new()
	debris.name = "StreetDebris"
	debris.position = pos
	add_child(debris)
	var rubble_colors := [Color(0.31, 0.30, 0.27), Color(0.22, 0.23, 0.21), Color(0.39, 0.36, 0.30)]
	var offsets := [
		Vector3(-0.55, 0.16, 0.10),
		Vector3(0.10, 0.12, -0.30),
		Vector3(0.58, 0.10, 0.24),
		Vector3(-0.18, 0.08, 0.62),
		Vector3(0.42, 0.20, -0.68)
	]
	for i in range(offsets.size()):
		var chunk := _detail(debris, "ConcreteRubble", Vector3(0.55, 0.28, 0.42) * scale_factor, offsets[i] * scale_factor, rubble_colors[i % rubble_colors.size()])
		chunk.rotation_degrees = Vector3(float(i * 13), float(i * 29), float(i * 17))
	_detail(debris, "BrokenPlank", Vector3(1.5, 0.10, 0.16) * scale_factor, Vector3(0.15, 0.22, 0.1) * scale_factor, Color(0.22, 0.16, 0.11))


func _shrub(pos: Vector3, size: float) -> void:
	var bush := MeshInstance3D.new()
	bush.name = "RoadsideShrub"
	var bush_mesh := SphereMesh.new()
	bush_mesh.radius = size
	bush_mesh.height = size * 1.65
	bush.mesh = bush_mesh
	bush.position = pos + Vector3(0, size * 0.65, 0)
	bush.material_override = _material(Color(0.13, 0.20, 0.11), 1.0)
	add_child(bush)


func _street_prop(pos: Vector3) -> void:
	var prop := Node3D.new()
	prop.name = "StreetFurniture"
	prop.position = pos
	add_child(prop)

	var bin := MeshInstance3D.new()
	bin.name = "AbandonedTrashBin"
	var bin_mesh := CylinderMesh.new()
	bin_mesh.top_radius = 0.34
	bin_mesh.bottom_radius = 0.30
	bin_mesh.height = 0.88
	bin.mesh = bin_mesh
	bin.position = Vector3(0, 0.44, 0)
	bin.material_override = _material(Color(0.20, 0.23, 0.21), 0.95)
	prop.add_child(bin)
	_detail(prop, "TrashBinLid", Vector3(0.72, 0.10, 0.72), Vector3(0, 0.91, 0), Color(0.13, 0.15, 0.14))

	var post := MeshInstance3D.new()
	post.name = "StreetSignPost"
	var post_mesh := CylinderMesh.new()
	post_mesh.top_radius = 0.035
	post_mesh.bottom_radius = 0.05
	post_mesh.height = 2.35
	post.mesh = post_mesh
	post.position = Vector3(1.0, 1.18, 0.0)
	post.material_override = _material(Color(0.18, 0.19, 0.17), 0.8)
	prop.add_child(post)
	_detail(prop, "StreetSignBoard", Vector3(0.72, 0.48, 0.08), Vector3(1.0, 2.05, 0.0), Color(0.26, 0.29, 0.25))
	_detail(prop, "StreetSignStripe", Vector3(0.54, 0.055, 0.025), Vector3(1.0, 2.05, -0.052), Color(0.62, 0.57, 0.38))




func _bench(pos: Vector3, rotation_y: float) -> void:
	var bench := Node3D.new()
	bench.name = "AbandonedStreetBench"
	bench.position = pos
	bench.rotation_degrees.y = rotation_y
	add_child(bench)
	_detail(bench, "BenchSeat", Vector3(1.8, 0.12, 0.48), Vector3(0, 0.55, 0), Color(0.25, 0.22, 0.17))
	_detail(bench, "BenchBack", Vector3(1.8, 0.62, 0.12), Vector3(0, 0.88, 0.22), Color(0.23, 0.20, 0.16))
	for side in [-0.68, 0.68]:
		_detail(bench, "BenchLeg", Vector3(0.10, 0.52, 0.38), Vector3(side, 0.27, 0), Color(0.16, 0.17, 0.15))


func _bus_stop(pos: Vector3) -> void:
	var shelter := Node3D.new()
	shelter.name = "AbandonedBusStop"
	shelter.position = pos
	add_child(shelter)
	var frame_color := Color(0.18, 0.21, 0.20)
	for x in [-2.0, 2.0]:
		for z in [-0.9, 0.9]:
			_detail(shelter, "ShelterPost", Vector3(0.10, 2.6, 0.10), Vector3(x, 1.3, z), frame_color)
	_detail(shelter, "ShelterRoof", Vector3(4.4, 0.16, 2.2), Vector3(0, 2.62, 0), Color(0.22, 0.24, 0.22))
	_detail(shelter, "ShelterBackPanel", Vector3(4.0, 1.75, 0.08), Vector3(0, 1.45, 0.92), Color(0.16, 0.20, 0.19))
	_detail(shelter, "BusStopSign", Vector3(0.62, 0.78, 0.10), Vector3(-2.25, 2.25, -0.05), Color(0.34, 0.37, 0.30))
	_detail(shelter, "ShelterBenchSeat", Vector3(3.1, 0.14, 0.58), Vector3(0, 0.48, -0.38), Color(0.25, 0.23, 0.19))
	_detail(shelter, "ShelterBenchBack", Vector3(3.1, 0.62, 0.12), Vector3(0, 0.82, 0.12), Color(0.22, 0.21, 0.18))
	for x in [-1.25, 1.25]:
		_detail(shelter, "ShelterBenchLeg", Vector3(0.12, 0.48, 0.12), Vector3(x, 0.24, -0.38), Color(0.12, 0.14, 0.13))



func _roadside_planter(pos: Vector3, size: Vector3) -> void:
	var planter := Node3D.new()
	planter.name = "AbandonedConcretePlanter"
	planter.position = pos
	add_child(planter)
	_box(planter, "PlanterBase", size, Vector3(0, size.y * 0.5, 0), Color(0.29, 0.29, 0.26))
	_detail(planter, "PlanterSoil", Vector3(size.x - 0.18, 0.08, size.z - 0.18), Vector3(0, size.y + 0.035, 0), Color(0.16, 0.13, 0.09))
	for i in range(5):
		var offset_x := (float(i) - 2.0) * (size.x * 0.13)
		_shrub(pos + Vector3(offset_x, size.y + 0.08, 0), 0.28 + float(i % 2) * 0.08)


func _drain_grate(pos: Vector3, rotation_y: float) -> void:
	var grate := Node3D.new()
	grate.name = "RoadDrainGrate"
	grate.position = pos
	grate.rotation_degrees.y = rotation_y
	add_child(grate)
	_detail(grate, "DrainFrame", Vector3(1.15, 0.035, 0.52), Vector3.ZERO, Color(0.20, 0.22, 0.20))
	for i in range(7):
		_detail(grate, "DrainSlot", Vector3(0.045, 0.018, 0.40), Vector3(-0.45 + float(i) * 0.15, 0.025, 0), Color(0.055, 0.06, 0.055))


func _utility_cabinet(pos: Vector3, rotation_y: float) -> void:
	var cabinet := Node3D.new()
	cabinet.name = "WeatheredStreetUtilityCabinet"
	cabinet.position = pos
	cabinet.rotation_degrees.y = rotation_y
	add_child(cabinet)
	_detail(cabinet, "CabinetConcreteFoot", Vector3(0.95, 0.12, 0.72), Vector3(0, 0.06, 0), Color(0.22, 0.22, 0.20))
	_detail(cabinet, "CabinetBody", Vector3(0.82, 1.18, 0.62), Vector3(0, 0.71, 0), Color(0.25, 0.29, 0.25))
	_detail(cabinet, "CabinetDoor", Vector3(0.66, 0.88, 0.035), Vector3(0, 0.72, -0.33), Color(0.19, 0.23, 0.20))
	_detail(cabinet, "CabinetHandle", Vector3(0.045, 0.20, 0.045), Vector3(0.24, 0.72, -0.36), Color(0.48, 0.45, 0.35))
	for vent_y in [0.38, 0.48, 0.58]:
		_detail(cabinet, "CabinetVent", Vector3(0.28, 0.025, 0.025), Vector3(-0.12, vent_y, -0.36), Color(0.08, 0.10, 0.09))


func _bollard(pos: Vector3) -> void:
	var post := MeshInstance3D.new()
	post.name = "WornSidewalkBollard"
	var mesh := CylinderMesh.new()
	mesh.top_radius = 0.12
	mesh.bottom_radius = 0.16
	mesh.height = 0.82
	post.mesh = mesh
	post.position = pos + Vector3(0, 0.41, 0)
	post.material_override = _material(Color(0.24, 0.26, 0.23), 0.9)
	add_child(post)
	_detail(self, "BollardReflectiveBand", Vector3(0.22, 0.10, 0.22), pos + Vector3(0, 0.58, 0), Color(0.55, 0.48, 0.34))


func _crosswalk(pos: Vector3, rotation_y: float) -> void:
	var crossing := Node3D.new()
	crossing.name = "FadedPedestrianCrossing"
	crossing.position = pos
	crossing.rotation_degrees.y = rotation_y
	add_child(crossing)
	var paint := Color(0.62, 0.60, 0.51)
	for i in range(7):
		_detail(crossing, "CrosswalkStripe", Vector3(0.72, 0.018, 2.4), Vector3(-2.52 + float(i) * 0.84, 0.025, 0), paint)


func _road_damage(pos: Vector3, scale_factor: float) -> void:
	var patch := Node3D.new()
	patch.name = "CrackedRoadPatch"
	patch.position = pos
	add_child(patch)
	var crack_color := _material(Color(0.055, 0.06, 0.058), 1.0)
	var crack_specs := [
		[Vector3(1.8, 0.018, 0.10), Vector3(0, 0.0, 0), -18.0],
		[Vector3(1.1, 0.018, 0.08), Vector3(-0.48, 0.0, 0.28), 32.0],
		[Vector3(0.85, 0.018, 0.07), Vector3(0.38, 0.0, -0.24), 68.0],
		[Vector3(0.72, 0.018, 0.07), Vector3(0.72, 0.0, 0.18), -42.0]
	]
	for spec in crack_specs:
		var line := MeshInstance3D.new()
		line.name = "AsphaltCrack"
		var line_mesh := BoxMesh.new()
		line_mesh.size = spec[0] * scale_factor
		line.mesh = line_mesh
		line.position = spec[1] * scale_factor
		line.position.y = 0.085
		line.rotation_degrees.y = float(spec[2])
		line.material_override = crack_color
		patch.add_child(line)

	var edge := MeshInstance3D.new()
	edge.name = "BrokenAsphaltEdge"
	var edge_mesh := BoxMesh.new()
	edge_mesh.size = Vector3(0.85, 0.025, 0.42) * scale_factor
	edge.mesh = edge_mesh
	edge.position = Vector3(-0.85, 0.075, 0.42) * scale_factor
	edge.rotation_degrees.y = -24.0
	edge.material_override = _material(Color(0.22, 0.22, 0.20), 1.0)
	patch.add_child(edge)


func _concrete_barrier(pos: Vector3, rotation_y: float) -> void:
	var barrier := Node3D.new()
	barrier.name = "RoadsideConcreteBarrier"
	barrier.position = pos
	barrier.rotation_degrees.y = rotation_y
	add_child(barrier)
	_box(barrier, "BarrierBase", Vector3(3.4, 0.28, 0.82), Vector3(0, 0.14, 0), Color(0.30, 0.30, 0.27))
	_box(barrier, "BarrierBody", Vector3(2.9, 0.82, 0.62), Vector3(0, 0.68, 0), Color(0.36, 0.35, 0.31))
	_detail(barrier, "BarrierTop", Vector3(2.9, 0.12, 0.62), Vector3(0, 1.15, 0), Color(0.25, 0.26, 0.23))
	for x in [-0.92, 0.92]:
		_detail(barrier, "FadedReflector", Vector3(0.34, 0.12, 0.035), Vector3(x, 0.83, -0.326), Color(0.58, 0.48, 0.30))


func _fence_line(start: Vector3, finish: Vector3) -> void:
	var delta := finish - start
	var length := delta.length()
	if length < 1.0:
		return
	var direction_angle := atan2(delta.x, delta.z)
	var post_count := int(length / 3.0)
	var metal_color := Color(0.20, 0.23, 0.21)
	var rail_color := Color(0.24, 0.26, 0.23)
	for i in range(post_count + 1):
		var distance := minf(float(i) * 3.0, length)
		var point := start + delta.normalized() * distance
		var post := MeshInstance3D.new()
		post.name = "PerimeterFencePost"
		var post_mesh := CylinderMesh.new()
		post_mesh.top_radius = 0.055
		post_mesh.bottom_radius = 0.075
		post_mesh.height = 2.4
		post.mesh = post_mesh
		post.position = point + Vector3(0, 1.2, 0)
		post.material_override = _material(metal_color, 0.82)
		add_child(post)
	for rail_y in [0.45, 1.25, 2.15]:
		var rail := MeshInstance3D.new()
		rail.name = "PerimeterFenceRail"
		var rail_mesh := BoxMesh.new()
		rail_mesh.size = Vector3(0.07, 0.07, length)
		rail.mesh = rail_mesh
		rail.position = (start + finish) * 0.5 + Vector3(0, rail_y, 0)
		rail.rotation.y = direction_angle
		rail.material_override = _material(rail_color, 0.78)
		add_child(rail)
	for i in range(1, int(length / 1.2)):
		var point := start + delta.normalized() * (float(i) * 1.2)
		var bar := MeshInstance3D.new()
		bar.name = "FenceVerticalBar"
		var bar_mesh := BoxMesh.new()
		bar_mesh.size = Vector3(0.035, 1.65, 0.035)
		bar.mesh = bar_mesh
		bar.position = point + Vector3(0, 1.2, 0)
		bar.material_override = _material(rail_color, 0.8)
		add_child(bar)


func _build_environment() -> void:
	var world_env := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	environment.sky = Sky.new()
	var sky_material := ProceduralSkyMaterial.new()
	sky_material.sky_top_color = Color(0.16, 0.25, 0.34)
	sky_material.sky_horizon_color = Color(0.62, 0.59, 0.49)
	sky_material.ground_bottom_color = Color(0.10, 0.12, 0.11)
	sky_material.ground_horizon_color = Color(0.34, 0.34, 0.29)
	sky_material.sun_angle_max = 18.0
	environment.sky.sky_material = sky_material
	# Atmosfera cinematográfica leve, calibrada para o renderer Mobile.
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color(0.48, 0.52, 0.58)
	environment.ambient_light_energy = 0.68
	environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	environment.adjustment_enabled = true
	environment.adjustment_brightness = 1.0
	environment.adjustment_contrast = 1.08
	environment.adjustment_saturation = 0.88
	environment.fog_enabled = true
	environment.fog_light_color = Color(0.53, 0.55, 0.52)
	environment.fog_light_energy = 0.72
	environment.fog_density = 0.0045
	environment.fog_sky_affect = 0.18
	environment.fog_aerial_perspective = 0.28
	world_env.environment = environment
	add_child(world_env)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -32, 0)
	sun.light_color = Color(1.0, 0.91, 0.78)
	sun.light_energy = 1.15
	sun.shadow_enabled = true
	sun.directional_shadow_max_distance = 110.0
	sun.shadow_bias = 0.035
	sun.shadow_blur = 2.0
	add_child(sun)

	_box(self, "Ground", Vector3(180, 1, 180), Vector3(0, -0.55, 0), Color(0.19, 0.25, 0.17))
	_box(self, "MainRoad", Vector3(12, 0.12, 150), Vector3(0, 0.02, -8), Color(0.12, 0.13, 0.13))
	for z in range(-72, 72, 8):
		_detail(self, "RoadMarking", Vector3(0.22, 0.025, 3.0), Vector3(0, 0.09, float(z)), Color(0.72, 0.68, 0.48))
	_box(self, "SidewalkLeft", Vector3(3, 0.25, 150), Vector3(-7.5, 0.08, -8), Color(0.34, 0.34, 0.30))
	_box(self, "SidewalkRight", Vector3(3, 0.25, 150), Vector3(7.5, 0.08, -8), Color(0.34, 0.34, 0.30))
	# Meio-fio e detalhes quebrados nas bordas das calçadas.
	_detail(self, "CurbLeft", Vector3(0.22, 0.34, 150), Vector3(-6.0, 0.16, -8), Color(0.27, 0.27, 0.24))
	_detail(self, "CurbRight", Vector3(0.22, 0.34, 150), Vector3(6.0, 0.16, -8), Color(0.27, 0.27, 0.24))
	_abandoned_car(Vector3(11.2, 0, -9), -12.0, Color(0.28, 0.29, 0.25))
	_abandoned_car(Vector3(-11.0, 0, -34), 18.0, Color(0.32, 0.25, 0.19))
	_debris_cluster(Vector3(-10.2, 0, -17.0), 1.15)
	_debris_cluster(Vector3(11.0, 0, 8.0), 0.9)
	_debris_cluster(Vector3(-24.0, 0, 17.0), 1.3)
	_road_damage(Vector3(-2.8, 0, -16.0), 1.2)
	_road_damage(Vector3(3.2, 0, 13.0), 0.9)
	_road_damage(Vector3(-1.5, 0, 31.0), 1.1)
	_concrete_barrier(Vector3(-3.8, 0, -31.0), 12.0)
	_concrete_barrier(Vector3(4.0, 0, 25.0), -8.0)
	_street_prop(Vector3(-8.9, 0, -4.0))
	_street_prop(Vector3(8.8, 0, 20.0))
	# Pequena praça de transporte no novo setor residencial.
	_bus_stop(Vector3(25, 0, 58))
	_bench(Vector3(-25, 0, 58), 90.0)
	_bench(Vector3(0, 0, 61), 0.0)
	_shrub(Vector3(-19, 0, 62), 1.0)
	_shrub(Vector3(19, 0, 62), 1.0)
	_debris_cluster(Vector3(31, 0, 43), 0.85)
	_road_damage(Vector3(-34, 0, 48), 0.8)
	# Detalhes urbanos adicionais nas esquinas e calçadas.
	_roadside_planter(Vector3(-24, 0, 54), Vector3(3.2, 0.65, 1.2))
	_roadside_planter(Vector3(42, 0, 54), Vector3(3.0, 0.65, 1.2))
	_drain_grate(Vector3(-6.0, 0.10, 12.0), 0.0)
	_drain_grate(Vector3(6.0, 0.10, 37.0), 0.0)
	_drain_grate(Vector3(-34.0, 0.10, 48.0), 90.0)
	_debris_cluster(Vector3(44, 0, 35), 0.75)
	_crosswalk(Vector3(0, 0.06, 46.0), 0.0)
	_crosswalk(Vector3(0, 0.06, -24.0), 0.0)
	for bollard_x in [-5.2, 5.2]:
		_bollard(Vector3(bollard_x, 0, 44.0))
		_bollard(Vector3(bollard_x, 0, -26.0))
	_utility_cabinet(Vector3(12.4, 0, -10.0), 90.0)
	_utility_cabinet(Vector3(-12.4, 0, 27.0), -90.0)

	for shrub_pos in [Vector3(-25, 0, -10), Vector3(-31, 0, 10), Vector3(26, 0, 12), Vector3(31, 0, -27), Vector3(-24, 0, -39), Vector3(24, 0, -39)]:
		_shrub(shrub_pos, 0.75)

	for lamp_z in [-62.0, -42.0, -22.0, -2.0, 18.0, 38.0, 58.0]:
		_street_lamp(Vector3(-9.4, 0, lamp_z))
		_street_lamp(Vector3(9.4, 0, lamp_z + 8.0))

	_building(Vector3(-16, 0, -18), 11, 10, 7, Color(0.34, 0.31, 0.26), Color(0.19, 0.19, 0.17))
	_building(Vector3(17, 0, -22), 12, 11, 9, Color(0.31, 0.33, 0.32), Color(0.16, 0.17, 0.17))
	_building(Vector3(-19, 0, 12), 10, 9, 5, Color(0.38, 0.35, 0.29), Color(0.20, 0.18, 0.15))
	_building(Vector3(19, 0, 14), 13, 10, 6, Color(0.30, 0.31, 0.28), Color(0.18, 0.18, 0.16))
	# Novo setor residencial alem da avenida principal.
	_box(self, "CrossStreet", Vector3(112, 0.12, 10), Vector3(0, 0.025, 48), Color(0.115, 0.125, 0.12))
	_box(self, "CrossStreetSidewalkNorth", Vector3(112, 0.22, 2.4), Vector3(0, 0.08, 54.2), Color(0.32, 0.32, 0.29))
	_box(self, "CrossStreetSidewalkSouth", Vector3(112, 0.22, 2.4), Vector3(0, 0.08, 41.8), Color(0.32, 0.32, 0.29))
	for x_mark in range(-52, 56, 8):
		_detail(self, "CrossStreetMarking", Vector3(3.0, 0.025, 0.20), Vector3(float(x_mark), 0.10, 48), Color(0.68, 0.64, 0.47))
	_building(Vector3(-49, 0, -20), 12, 11, 6, Color(0.34, 0.32, 0.27), Color(0.19, 0.18, 0.16))
	_building(Vector3(49, 0, -18), 11, 12, 8, Color(0.29, 0.31, 0.30), Color(0.17, 0.18, 0.17))
	_building(Vector3(-49, 0, 20), 13, 10, 5, Color(0.37, 0.33, 0.27), Color(0.20, 0.18, 0.15))
	_building(Vector3(49, 0, 22), 12, 11, 7, Color(0.30, 0.32, 0.29), Color(0.18, 0.19, 0.16))
	for extra_tree in [Vector3(-60, 0, -42), Vector3(60, 0, -38), Vector3(-60, 0, 42), Vector3(60, 0, 42)]:
		_tree(extra_tree)

	for i in range(8):
		var x := float((i % 4) * 7 - 10)
		var z := float((i / 4) * -8 - 7)
		_box(self, "TrainingCover", Vector3(3.2, 1.8, 0.8), Vector3(x, 0.4, z), Color(0.27, 0.29, 0.25))
	_box(self, "Tower", Vector3(4, 5, 4), Vector3(28, 2, -14), Color(0.31, 0.30, 0.26))
	_box(self, "Wall", Vector3(16, 2.4, 0.7), Vector3(-13, 0.65, -13), Color(0.25, 0.28, 0.24))
	# Cercas antigas delimitam a área urbana sem fechar as rotas principais.
	_fence_line(Vector3(-65, 0, -70), Vector3(-65, 0, 70))
	_fence_line(Vector3(65, 0, -70), Vector3(65, 0, 70))
	_fence_line(Vector3(-65, 0, -70), Vector3(65, 0, -70))
	for tree_pos in [Vector3(-29, 0, -12), Vector3(-30, 0, 5), Vector3(30, 0, 8), Vector3(29, 0, -32), Vector3(-27, 0, -35)]:
		_tree(tree_pos)

func _build_player() -> void:
	player_controller = CharacterBody3D.new()
	player_controller.name = "Player"
	player_controller.position = Vector3(0, 1.0, 5)
	player_controller.set_script(load("res://Scripts/soldier_controller.gd"))
	add_child(player_controller)

func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var title := Label.new()
	title.text = "ÚLTIMA QUEDA  |  TREINAMENTO"
	title.position = Vector2(24, 18)
	title.add_theme_font_size_override("font_size", 22)
	layer.add_child(title)
	var hint := Label.new()
	hint.text = "Celular: lado esquerdo move • arraste o lado direito para olhar"
	hint.position = Vector2(24, 54)
	hint.add_theme_font_size_override("font_size", 15)
	layer.add_child(hint)
	status_label = Label.new()
	status_label.name = "MatchStatus"
	status_label.text = "TREINAMENTO • NO SOLO"
	status_label.set_anchors_preset(Control.PRESET_TOP_RIGHT)
	status_label.position = Vector2(-330, 20)
	status_label.size = Vector2(306, 36)
	status_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	status_label.add_theme_font_size_override("font_size", 17)
	layer.add_child(status_label)
	drop_button_ref = _action_button(layer, "INICIAR QUEDA", Vector2(-300, -100))
	var drop_button := drop_button_ref
	drop_button.custom_minimum_size = Vector2(112, 58)
	drop_button.size = Vector2(112, 58)
	drop_button.pressed.connect(Callable(self, "_start_drop_from_aircraft"))
	parachute_button_ref = _action_button(layer, "PARAQUEDAS", Vector2(-180, -100))
	var chute_button := parachute_button_ref
	chute_button.custom_minimum_size = Vector2(112, 58)
	chute_button.size = Vector2(112, 58)
	chute_button.pressed.connect(Callable(player_controller, "mobile_deploy_parachute"))
	var jump_button := _action_button(layer, "PULAR", Vector2(-100, -170))
	jump_button.pressed.connect(Callable(player_controller, "mobile_jump"))
	var break_button := _action_button(layer, "QUEBRAR", Vector2(-100, -100))
	break_button.pressed.connect(Callable(player_controller, "mobile_break_window"))
	var sprint_button := _action_button(layer, "CORRER: OFF", Vector2(-100, -240))
	sprint_button.custom_minimum_size = Vector2(112, 58)
	sprint_button.size = Vector2(112, 58)
	sprint_button.pressed.connect(Callable(self, "_toggle_mobile_sprint").bind(sprint_button))


func _toggle_mobile_sprint(button: Button) -> void:
	sprint_enabled = not sprint_enabled
	if player_controller != null and player_controller.has_method("mobile_set_sprint"):
		player_controller.call("mobile_set_sprint", sprint_enabled)
	button.text = "CORRER: ON" if sprint_enabled else "CORRER: OFF"


func _start_drop_from_aircraft() -> void:
	if player_controller == null or transport_plane == null:
		return
	if player_controller.drop_active:
		return
	if player_controller.has_method("mobile_start_drop"):
		player_controller.global_position = transport_plane.to_global(Vector3(0, -0.65, 8.4))
		player_controller.call("mobile_start_drop")


func _action_button(layer: CanvasLayer, caption: String, offset: Vector2) -> Button:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(82, 58)
	button.size = Vector2(82, 58)
	button.set_anchors_preset(Control.PRESET_BOTTOM_RIGHT)
	button.position = offset
	button.add_theme_font_size_override("font_size", 15)
	layer.add_child(button)
	return button

func _plane_part(parent: Node3D, name: String, size: Vector3, pos: Vector3, color: Color) -> MeshInstance3D:
	var mesh := BoxMesh.new()
	mesh.size = size
	var part := MeshInstance3D.new()
	part.name = name
	part.mesh = mesh
	part.position = pos
	part.material_override = _material(color, 0.62)
	parent.add_child(part)
	return part

func _build_transport_plane() -> void:
	transport_plane = Node3D.new()
	transport_plane.name = "TransportAircraft"
	transport_plane.position = Vector3(0, 35, 5)
	transport_plane.rotation_degrees.y = 180
	add_child(transport_plane)
	var paint := Color(0.23, 0.27, 0.23)
	var dark := Color(0.09, 0.11, 0.10)
	_plane_part(transport_plane, "Fuselage", Vector3(2.2, 2.0, 13.0), Vector3(0, 0, 0), paint)
	_plane_part(transport_plane, "Nose", Vector3(1.8, 1.55, 2.0), Vector3(0, 0.12, -7.0), dark)
	_plane_part(transport_plane, "MainWing", Vector3(17.0, 0.32, 3.0), Vector3(0, 0.55, -1.2), paint)
	_plane_part(transport_plane, "TailWing", Vector3(7.0, 0.24, 1.8), Vector3(0, 0.65, 5.2), paint)
	_plane_part(transport_plane, "TailFin", Vector3(0.28, 2.6, 2.2), Vector3(0, 1.55, 5.5), paint)
	_plane_part(transport_plane, "CargoDoor", Vector3(1.75, 1.55, 0.16), Vector3(0, -0.45, 6.55), dark)
	_plane_part(transport_plane, "RearRamp", Vector3(1.9, 0.16, 2.4), Vector3(0, -1.15, 7.6), paint)
	for side in [-1.0, 1.0]:
		for window_index in range(4):
			var cabin_window := _plane_part(transport_plane, "CabinWindow", Vector3(0.08, 0.28, 0.42), Vector3(side * 1.12, 0.35, -3.5 + float(window_index) * 1.65), Color(0.07, 0.13, 0.16))
			cabin_window.material_override.metallic = 0.35
	for side in [-1.0, 1.0]:
		_plane_part(transport_plane, "Engine", Vector3(1.15, 1.15, 3.4), Vector3(side * 4.2, 0.1, -1.3), dark)
		var prop := Node3D.new()
		prop.name = "Propeller"
		prop.position = Vector3(side * 4.2, 0.1, -3.1)
		transport_plane.add_child(prop)
		_plane_part(prop, "BladeA", Vector3(0.16, 2.7, 0.18), Vector3.ZERO, Color(0.045, 0.05, 0.045))
		var blade_b := _plane_part(prop, "BladeB", Vector3(0.16, 2.7, 0.18), Vector3.ZERO, Color(0.045, 0.05, 0.045))
		blade_b.rotation.z = PI * 0.5
		plane_propellers.append(prop)
	for side in [-1.0, 1.0]:
		_plane_part(transport_plane, "CockpitGlass", Vector3(0.72, 0.65, 0.12), Vector3(side * 0.48, 0.58, -5.7), Color(0.10, 0.18, 0.21))

func _process(delta: float) -> void:
	plane_clock += delta
	if player_controller != null:
		if drop_button_ref != null:
			drop_button_ref.disabled = player_controller.drop_active
		if parachute_button_ref != null:
			parachute_button_ref.disabled = not player_controller.drop_active or player_controller.parachute_deployed
	if status_label != null and player_controller != null:
		if player_controller.drop_active and player_controller.parachute_deployed:
			status_label.text = "PARAQUEDAS ABERTO"
		elif player_controller.drop_active:
			status_label.text = "QUEDA LIVRE"
		else:
			status_label.text = "TREINAMENTO • NO SOLO"
	for prop in plane_propellers:
		prop.rotation.z += delta * 24.0
	if transport_plane != null:
		transport_plane.position.x = sin(plane_clock * 0.12) * 0.8
		transport_plane.position.z = 5.0 + sin(plane_clock * 0.08) * 2.0
