extends Node3D

func _ready() -> void:
	_build_environment()
	_build_player()
	_build_hud()

func _material(color: Color, roughness := 0.9) -> StandardMaterial3D:
	var mat := StandardMaterial3D.new()
	mat.albedo_color = color
	mat.roughness = roughness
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

func _build_environment() -> void:
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -32, 0)
	sun.light_energy = 1.25
	add_child(sun)
	var ground := _box(self, "Ground", Vector3(100, 1, 100), Vector3(0, -0.55, 0), Color(0.19, 0.25, 0.17))
	ground.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	for i in range(8):
		var x := float((i % 4) * 7 - 10)
		var z := float((i / 4) * -8 - 7)
		_box(self, "TrainingCover", Vector3(3.2, 1.8, 0.8), Vector3(x, 0.4, z), Color(0.27, 0.29, 0.25))
	_box(self, "Tower", Vector3(4, 5, 4), Vector3(12, 2, -14), Color(0.31, 0.30, 0.26))
	_box(self, "Wall", Vector3(16, 2.4, 0.7), Vector3(-13, 0.65, -13), Color(0.25, 0.28, 0.24))

func _build_player() -> void:
	var player := CharacterBody3D.new()
	player.name = "Player"
	player.position = Vector3(0, 0.2, 5)
	player.set_script(load("res://Scripts/soldier_controller.gd"))
	add_child(player)

func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var title := Label.new()
	title.text = "ÚLTIMA QUEDA  |  TREINAMENTO"
	title.position = Vector2(24, 18)
	title.add_theme_font_size_override("font_size", 22)
	layer.add_child(title)
	var hint := Label.new()
	hint.text = "Celular: lado esquerdo move • lado direito olha • toque no canto inferior direito pula"
	hint.position = Vector2(24, 54)
	hint.add_theme_font_size_override("font_size", 15)
	layer.add_child(hint)
