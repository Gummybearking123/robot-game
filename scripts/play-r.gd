extends CharacterBody2D

const SPEED = 300.0
const JUMP_VELOCITY = -400.0
const GRAVITY = 980.0
const COYOTE_TIME = 0.15

var _loaded_script = null
var _coyote_timer = 0.0

func _ready():
	# Connect signal from CanvasLayer
	var canvas_layer = get_node_or_null("/root/Game/CanvasLayer")
	if canvas_layer:
		canvas_layer.connect("RunScriptRequested", _on_run_script_requested)
		print("Connected to RunScriptRequested signal.")
	else:
		print("Error: CanvasLayer not found!")

func _physics_process(delta):
	var velocity = velocity

	# Apply gravity
	if not is_on_floor():
		_coyote_timer -= delta
		velocity.y += GRAVITY * delta
	else:
		_coyote_timer = COYOTE_TIME

	# Handle jump with coyote time
	if Input.is_action_just_pressed("ui_accept") and _coyote_timer > 0:
		velocity.y = JUMP_VELOCITY
		_coyote_timer = 0  # Disable coyote time after jump

	# Handle movement
	var direction = Input.get_axis("ui_left", "ui_right")
	if direction != 0:
		velocity.x = direction * SPEED
	else:
		velocity.x = move_toward(velocity.x, 0, SPEED)

	velocity = velocity
	move_and_slide()

	# Run script on input
	if Input.is_action_just_pressed("run_script"):
		run_script()

func _on_run_script_requested():
	run_script()

func run_script():
	print("RunScript() called in play_r!")
	var saved_script = "res://scripts/output.gd"
	
	if not ResourceLoader.exists(saved_script):
		print("PLAY-R cannot find saved script: " + saved_script)
		return
	
	_loaded_script = load(saved_script)
	
	if not _loaded_script:
		print("PLAY-R FAILED TO LOAD SCRIPT")
		return

	var script_instance = Node.new()
	script_instance.set_script(_loaded_script)
	add_child(script_instance)

	if script_instance.has_method("_run"):
		script_instance.call("_run", self)
	else:
		print("Script does not contain the _run function")
