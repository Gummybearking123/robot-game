extends Control
onready var code_mode_button = $CodeModeButton  # Reference to the UI button

var code_mode_active = false  # Track if code mode is enabled

func _ready():
	code_editor.visible = false  # Hide the editor initially
	run_button.visible = false  # Hide "Run" button
	code_mode_button.connect("pressed", self, "_toggle_code_mode")

func _toggle_code_mode():
	code_mode_active = !code_mode_active  # Toggle state
	code_editor.visible = code_mode_active
	run_button.visible = code_mode_active
