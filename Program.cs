using System;
using System.Threading;
using NAudio.Wave;

var music = new AudioFileReader(@"C:\Users\BOSS\Downloads\Calcifer you're being so obedient. (Howl's Moving Castle playlist).mp3");
var musicPlayer = new WaveOutEvent();
music.Volume = 0.4f;
musicPlayer.Init(music);
musicPlayer.Play();


var typing = new AudioFileReader(@"C:\Users\BOSS\Downloads\[ASMR] 90's keyboard typing ✨no talking.mp3");
var typingPlayer = new WaveOutEvent();
typing.Volume = 1.0f;
typingPlayer.Init(typing);

string text = "Willkommen, das ist eine Alltagssimulation.\n";

typing.Position = 0;
typingPlayer.Play();

foreach (char c in text)
{
    Console.Write(c);
    Thread.Sleep(70);
}
typingPlayer.Stop();

text = "Wie heißt du?: ";

typing.Position = 0;
typingPlayer.Play();

foreach(char c in text)
{
    Console.Write(c);
    Thread.Sleep(70);
}
typingPlayer.Stop();

string name = Console.ReadLine();

text = $"Es ist schön dich kennenzulernen {name}\n";

typing.Position = 0;
typingPlayer.Play();


foreach (char c in text)
{
    Console.Write(c);
    Thread.Sleep(70);
}
typingPlayer.Stop();

text = "Wie alt bist du?: ";

typingPlayer.Play();
typing.Position = 0;

foreach (char c in text)
{
    Console.Write(c);
    Thread.Sleep(70);
}
typingPlayer.Stop();

int age = Convert.ToInt32(Console.ReadLine());
text = $"Verstehe {name}, du bist also {age} Jahre alt.\n";
if( age <= 10)
{
    typingPlayer.Play();
    typing.Position = 0;

    foreach (char c in text)
    {
        Console.Write(c);
        Thread.Sleep(70);
    }
    typingPlayer.Stop();

    text = "Bist du bereit, das Spiel zu starten?: (ja/nein)\n";
    foreach(char c in text)
    {
        Console.Write(c);
        Thread.Sleep(70);
    }
    string Input = Console.ReadLine();
    if(Input == "j" || Input == "ja")
    { 
        text = "Spiel fängt gleich an. Schalte das Pc nicht aus.\n";
         
        typingPlayer.Play();
        typing.Position = 0;

        text = "Bitte drück eine beliebige Taste.";
        foreach(char c in text)
        {
            Console.Write(c);
            Thread.Sleep(70);
        }
            typingPlayer.Stop();


            while(Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
            Console.ReadKey(true);
            Console.Clear();

            text = "Spiel wird geladen... ";

            Console.CursorVisible = false;
            Console.Clear();

            for (int i = 0; i < text.Length; i++)
            {
                Console.SetCursorPosition(0, 0);
                Console.WriteLine(new string (' ',i) + text[i] + new string (' ',text.Length));
                Console.WriteLine(text.Substring(0, i) + ' ' + text.Substring(i+1));
                Thread.Sleep(80);
            }
            Console.CursorVisible = true;
    }      
    
}
    







