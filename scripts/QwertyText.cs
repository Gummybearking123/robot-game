using Godot;
using System;
using System.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks.Dataflow;
using System.Text.RegularExpressions;

public partial class QwertyText : Node2D
{
	private RichTextLabel texty;
	private List<string> dialogueChunks = new List<string>();
	private int currentChunkIndex = 0;
	private bool isWaiting = false;

	private bool textfinished = false;

	public string scene;
	
	public string tutorialText = "";
	public string tutorialScript = "res://scripts/TutorialScript.txt"; // saves the script of the player's input as a string
	[Signal]
	public delegate void AwaitCommandsEventHandler(string text); // this signal is used for idk tbh
	private Dictionary<string, Action<string>> sceneHandler;
	public override void _Ready()
	{
		texty = GetNode<RichTextLabel>("Text");
		if (!HasSignal(nameof(AwaitCommandsEventHandler)))
		{
			AddUserSignal(nameof(AwaitCommandsEventHandler)); 
		}
		else
		{
			GD.Print("Signal AwaitCommandsEventHandler does not exist!");
		}
		//This dictionary handles every cutscene end and start scenario

		sceneHandler = new Dictionary<string, Action<string>>
		{
			// the first string refers to the 'scene' value
			// the second string at the end refers to the message it sends to the level
			{"tutorial", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "print")},
            {"conttutorial", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "move")},
            {"boolstart", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "boolstart")},
            {"boolcont", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "boolcont")},
            {"listintro", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "listintro")},
			{"listcont", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "listcont")},
			{"listfill", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "listfill")},
			{"listfull", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "listfull")},
			{"listend", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "listend")},
			{"loops", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "loops")},
			{"platform", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "platform")},
			{"tuple", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "tuple")},
			{"tuplecont", (s) => EmitSignal(nameof(AwaitCommandsEventHandler), "tuplecont")},

		};

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// Check for button press (e.g., Spacebar)
		if (isWaiting && Input.IsActionJustPressed("ui_accept")) // use your button input action
		{
			isWaiting = false;
			DisplayDaNextChunk();
		}
	}
	
	public void ReadTutorial(){
		scene = "tutorial";
		GD.Print("Reading Tutorial Data");
		texty.Text = "";
		string tutorialText = @" Press the spacebar to continue cutscenes. Welcome to PLAY-R, where I, QWERTY, your vastly superior virtual assistant—will attempt to teach you the basics of coding.
		Let's see if your vocal processor even works. Try outputting a simple message. Outputting message works by using the 'print' function. This function is able to print variables such as strings.
		Strings are data types that consist of alphanumerical characters (letters and numbers).
		Basically anything with quotation marks like ths ''Hi'' would be considered a string. Now to get you to output one.
		There will be a button for you to press in the top left.
		To output a message, type exactly: print(""Hello World"").";
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		DisplayDaNextChunk();
	
	}

	public void ContinueTutorial(){
		scene = "conttutorial";
		textfinished = false;
		currentChunkIndex = 0;
		texty.Text = "";
		GD.Print("Continuing to read Tutorial Data");
		tutorialText = @"Ok, so you are capable of basic speech.
		Now let's see if you movement systems are functioning correctly.
		Try moving around this area. You can press spacebar to jump. Make sure to reach the flag pole."; 
		// tutorialText = "Skipped";
		//Read(output); not just reading the whole text file
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("CONT TUTORIAL DIALOGUE CHUNKS!!!!!!");
		DisplayDaNextChunk();
	}

	public void Platform(){
		scene = "platform";
		GD.Print("platform segment"); texty.Text = "";
		texty.Text = "";
		tutorialText = @"Fun Fact, you can use your mouse cursor to hover over certain elements!
		In this level you can interact with a variable called movingplat. Non robotic objects like this will need to be referred to with the 'var' keyword!
		The platform takes integers and uses them to change the speed of the platform.
		Currently, it has a speed of zero, hence it isn't moving. So to increase its speed type var movingplat = and then any floating point number."; 
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("Ending the basic tutorial section now!"); 
		DisplayDaNextChunk();
	}

	public void TupleBot(){
		scene = "tuple";
		GD.Print("tuplebot"); texty.Text = "";
		texty.Text = "";
		tutorialText = @"Tuplebots differ listbots in how they store their information!
		Lists are much more customisable with the ability to change their size and the types of info they store.
		Tuples have fixed sizes and information within them cannot be editted in any way.
		In this project, however the size of the lists are fixed, but that is for the sake of making the concept simpler.
		Change the content of the listbot to be the same as the tuplebot"; 
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("Tupling the bot"); 
		DisplayDaNextChunk();
	}

	public void LoopsandListIndex(){
		scene = "loops";
		GD.Print("loops"); texty.Text = "";
		texty.Text = "";
		tutorialText = @"Now let's learn how to use repeat loops and list indexing!
		With a repeat loop, you can make certain commands run multiple times!
		This is useful if you want to quickly build a repeating pattern in a list!
		For example:
		repeat 3 {
    		listbot.add(red)
		}.

		This will add 'red' to the listbot three times!
		You can also directly change items at a specific index in the list! 
		Lists start counting at 0, so the first item is index 0, the second is index 1, and so on!
		To change the first ball in the list to blue, you’d write:
		listbot[0] = blue
		Try using a repeat block to build a list, and then use indexing to change specific colours!
		Remember, you can also use comments with '#' if you want to leave notes!
		Now go ahead and test it yourself!"; 
		dialogueChunks = SplitTextIntoSlightlySmallerChunks(tutorialText);
		GD.Print("Ending the basic tutorial section now!"); 
		DisplayDaNextChunk();
	}

	public void TupleCont(){
		scene = "tuplecont";
		GD.Print("tuplebot lvl end"); texty.Text = "";
		texty.Text = "";
		tutorialText = @"Fantastic! I will let you get on with the rest of the level now."; 
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("Tupling the bot... again"); 
		DisplayDaNextChunk();
	}

	public void ListBotIntro()
	{
		scene = "listintro";
		currentChunkIndex = 0;
		GD.Print("Starting new text for boolean lesson");
		texty.Text = "";

		
		tutorialText = @"Welcome to the List tutorial. Here we will explain what lists and tuples are and how to use them.";
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("listbotintro");
		DisplayDaNextChunk();

	}

	public void ListBotCont()
	{
		scene = "listcont";
		currentChunkIndex = 0;
		GD.Print("starting list continue");
		texty.Text = "";
		tutorialText = @"This robot is called a 'ListBot'. They can display the contents of a list so that you can better understand how they work!
		This version of the ListBot contains strings; more specifically colours! Try adding a colour to the list! The colours it understands are red, blue, green, yellow, purple, pink, orange, white and black!
		To do this, you would need to type listbot.add(colour) where colour is an actual colour!";

		dialogueChunks = SplitTextIntoSlightlySmallerChunks(tutorialText);
		GD.Print("listbotintro");
		DisplayDaNextChunk();
	}

	public void ListBotFill()
	{
		scene = "listfill";
		currentChunkIndex = 0;
		GD.Print("Time to fill the list"); texty.Text = "";
		tutorialText = @"Amazing! Now, continue adding colours to the list.";

		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("listbotintro");
		DisplayDaNextChunk();
	}

	public void ListBotFull()
	{
		scene = "listfull";
		currentChunkIndex = 0;
		GD.Print("List now full"); texty.Text = "";
		tutorialText = @"Normally there is no limit to lists and the programmer is able to add as many strings as they like!
		For the purposes of this lesson the capacity of the ListBots have been set to 5! 
		In order to add more colours to the list you must first remove some of the existing colours!
		Try removing a colour by typing listbot.remove(colour)!";

		dialogueChunks = SplitTextIntoSlightlySmallerChunks(tutorialText);
		GD.Print("listbotintro");
		DisplayDaNextChunk();
	}

	public void ListBotEnd(){
		scene = "listend";
		GD.Print("Moving on with level"); texty.Text = "";
		texty.Text = "";
		tutorialText = @" Excellent, you really catch on quickly! You can also define string values in other variables. 
		You could make a string called string colour = 'blue' then say print(colour) and blue will be outputted. The same also works for integers with the int variable.
		Anyway you seem to understand the basics of how to interact with lists so I will let you continue on your own for now."; 
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("Ending the basic tutorial section now!"); 
		DisplayDaNextChunk();
	}

	public void BoolLessonStart()
	{
		scene = "boolstart";
		currentChunkIndex = 0;
		GD.Print("Starting new text for boolean lesson");
		texty.Text = "";

		
		tutorialText = @"This tutorial will be centered around booleans. A boolean is a data type with only two possible values.
		These are read by computers as 1s and 0s. Though you humans will typically refer to the two options as true or false.
		Above me, you should notice an insect shaped robot. This is known as boolbot. They are little creatures that light up or dim down whether or not its value is true or false. 
		Try seeing if you are able to change its value. Remember that you can see find the name of entity in the game by hovering the mouse cursor over them.
		Set 'bool A' to true";
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("CONT TUTORIAL DIALOGUE CHUNKS!!!!!!");
		DisplayDaNextChunk();

	}

	public void MoreBoolLessons()
	{
		scene = "boolcont";
		currentChunkIndex = 0;
		GD.Print("Continue the text for boolean lesson");
		texty.Text = "";

		
		tutorialText = @"Very Good! These boolbots are linked to laser barriers. You will need to correctly change the values of booleans to progress.
		By the end of this level you should have a pretty good understanding of booleans and how to use them.";
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("MORE TUTORIAL DIALOGUE CHUNKS!!!!!!");
		DisplayDaNextChunk();

	}

	private List<string> SplitTextIntoLittleChunks(string texo){
		List<string> chunks = new List<string>(); // creates a new instance of a list to store stuff
		// splits up the text file into different chunks when it sees the displayed characters below
		string[] sentences = texo.Split(new char[] {'.','?','!','*'}, System.StringSplitOptions.RemoveEmptyEntries);
		GD.Print("Split Text works!");
		foreach (string sentence in sentences)
		{
			chunks.Add(sentence.Trim()); //Goodbye Whitespace
		}
		GD.Print("returning chunks!");
		return chunks;
	}

	// A version of split into little chunks that allows fullstops and stuff
	private List<string> SplitTextIntoSlightlySmallerChunks(string texo){
		List<string> chunks = new List<string>(); // creates a new instance of a list to store stuff
		// splits up the text file into different chunks when it sees the displayed characters below
		string[] sentences = texo.Split(new char[] {'?','!','*'}, System.StringSplitOptions.RemoveEmptyEntries);
		GD.Print("Split Text works!");
		foreach (string sentence in sentences)
		{
			chunks.Add(sentence.Trim()); //Goodbye Whitespace
		}
		GD.Print("returning chunks!");
		return chunks;
	}

	private async void DisplayDaNextChunk()
	{
		//checks to make sure that the current chunk is less than the total amount of chunks
		if (currentChunkIndex < dialogueChunks.Count){
			string chunk = dialogueChunks[currentChunkIndex];
			currentChunkIndex++; // increases chunk index
			await Read(chunk);
			isWaiting = true;
		}
		else{
			GD.Print("Dialogue finished");
			if(sceneHandler.TryGetValue(scene, out var action))
			{
				action(scene);
				currentChunkIndex = 0;
			}
			else{
				GD.Print("AWW HELL NAW!!!");
			}
		}

	}


    //The code that creates the scrolling text effect. It is because every indiviual char in the text string is added on at a time
	// with a timer of 0.5 frames via a for loop
	public async Task Read(string text)
	{
		texty.Text = "";
		float appeartime = 0.5f;	// time it takes for each char to appear
		float speed = appeartime / (float)(text.Length - 1);
		foreach(char c in text){ // the forloop in question
			texty.Text += c;
			await ToSignal(GetTree().CreateTimer(speed), Timer.SignalName.Timeout);
		}
	}
}
