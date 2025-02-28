extends Node

# Function to run when script is loaded
func _run(player):
	print("Hello from output.gd!")  # This prints to the output console
	player.speak("Hello World")  # This makes the player "say" something
