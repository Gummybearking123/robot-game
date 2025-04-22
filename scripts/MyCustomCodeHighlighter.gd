extends CodeHighlighter

func _init():
	# Highlight single-line comments (e.g., Python-style # comments)
	add_color_region("#", "", Color(0.5, 0.5, 0.5), true)  

	# Highlight double-quoted strings
	add_color_region("\"", "\"", Color(1, 1, 0), false)  

	# Highlight single-quoted strings
	add_color_region("'", "'", Color(1, 1, 0), false)  

	# Highlight multi-line strings (Python-style triple quotes)
	add_color_region("\"\"\"", "\"\"\"", Color(1, 0.5, 0), false)  
	add_color_region("'''", "'''", Color(1, 0.5, 0), false)
	
	#Highlights certain words
	var wordies = ['var','print','return','repeat']
	for a in wordies:
		add_keyword_color(a,Color("0E8D96FF")) # blue
	
	#Highlights constants
	var constants = [
		'true', 'false', 'null', 'self'
	]
	for c in constants:
		add_keyword_color(c, Color("1E8449FF")) # Green for visibility
	
	# Highlights different types
	var types = ['int','float','string','bool']
	for t in types:
		add_keyword_color(t,Color("240B4A")) #Purple because it is also readable


			
