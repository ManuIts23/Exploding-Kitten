extends Node3D


func _ready() -> void:
	var camera := Camera3D.new()
	camera.position = Vector3(0, 0, 14)
	add_child(camera)
	add_child(DirectionalLight3D.new())

	# The table lets the player use every zone below it
	var table := CardTable3D.new()
	add_child(table)

	var hand := CardZone3D.new()
	hand.name = "Hand"
	hand.layout = CardFanLayout.new()
	hand.position = Vector3(0, -3, 0)
	table.add_child(hand)

	var pile := CardZone3D.new()
	pile.name = "Pile"
	pile.layout = CardPileLayout.new()
	pile.position = Vector3(0, 3, 0)
	table.add_child(pile)

	for i in 5:
		hand.add_card(make_card(str(i + 1)))

	table.cards_moved.connect(
		func(move: CardMove): print("%s went to the %s" % [move.cards[0].name, move.to_zone.name])
	)


## A card is any Node3D content inside a CardNode3D, facing +Z. Here: a coloured card with a number.
func make_card(text: String) -> CardNode3D:
	var card := CardNode3D.new()
	card.name = text
	var paint := StandardMaterial3D.new()
	paint.albedo_color = Color.from_hsv(randf(), 0.35, 1.0)
	var quad := QuadMesh.new()
	quad.size = card.size
	quad.material = paint
	var face := MeshInstance3D.new()
	face.mesh = quad
	card.add_child(face)
	var label := Label3D.new()
	label.text = text
	label.font_size = 160
	label.modulate = Color.BLACK
	label.position.z = 0.01
	card.add_child(label)
	return card
