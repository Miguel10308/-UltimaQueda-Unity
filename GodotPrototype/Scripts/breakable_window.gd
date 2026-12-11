extends StaticBody3D

@export var glass_color := Color(0.34, 0.52, 0.57, 0.48)
var broken := false

func break_window() -> void:
	if broken:
		return
	broken = true
	collision_layer = 0
	collision_mask = 0
	for child in get_children():
		if child is CollisionShape3D or child is MeshInstance3D:
			child.queue_free()
	var particles := GPUParticles3D.new()
	particles.amount = 24
	particles.lifetime = 0.65
	particles.one_shot = true
	particles.position = Vector3.ZERO
	var process := ParticleProcessMaterial.new()
	process.direction = Vector3(0, 0.4, 1)
	process.spread = 65.0
	process.initial_velocity_min = 1.2
	process.initial_velocity_max = 3.0
	process.gravity = Vector3(0, -5.0, 0)
	particles.process_material = process
	var shard := BoxMesh.new()
	shard.size = Vector3(0.08, 0.08, 0.025)
	var mat := StandardMaterial3D.new()
	mat.albedo_color = glass_color
	mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	shard.material = mat
	particles.draw_pass_1 = shard
	add_child(particles)
	particles.emitting = true
	await get_tree().create_timer(0.8).timeout
	queue_free()
