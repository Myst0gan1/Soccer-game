extends MatchClient


func _on_joystick_analogic_change(move: Vector2) -> void:
	var cam_aligned_move = get_camera_aligned_direction(Vector3(move.x, 0.0, move.y))
	player_input.on_input_event.emit(cam_aligned_move)

func _on_joystick_analogic_just_pressed() -> void:
	player_input.on_state_change.emit("Movement", "Pressed")

func _on_joystick_analogic_released() -> void:
	player_input.on_state_change.emit("Movement", "Released")
	
func get_camera_aligned_direction(move: Vector3) -> Vector3:
	if move == Vector3.ZERO:
		return move

	var camera := get_viewport().get_camera_3d()
	if camera == null:
		push_warning("No active camera found")
		return move

	var yaw := camera.global_transform.basis.get_euler().y
	return move.rotated(Vector3.UP, yaw)
