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
	
	var wordies = ['var','print','return']
	for a in wordies:
		add_keyword_color(a,Color("0E8D96FF"))




			
