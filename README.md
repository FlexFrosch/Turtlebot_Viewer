# Turtlebot_Viewer

## Beschreibung 

In diesem Teil des Projektes werden die Kartendaten vom Backend dargestellt.
Diese Daten werden einerseits als Liste von Karten aufgelistet und bei Anklick im rechten Bereich wird eine genauere Beschreibung 
angezeigt.
Zusätzlich wird auch in der Mitte die dazugehörige Karte angezeigt.

## Wie startet man diesen Viewer?

Man kann entweder direkt die .exe starten oder im Visual Studio F5 oder den grünen Pfeil drücken.

## Wie der Viewer funktioniert.

Ganz oben neben dem "Backend" kann man die zugehörige URL eingeben und per "verbinden" Button sich mit dem Backend verbinden. Standardwert ist hier einfach der localhost.
Bevor man auf verbinden klickt sollte das Backend aber schon am laufen sein.
Man kann sich auch, wenn man selbst die URL eingibt, per Enter-Taste verbinden.

Rechts oben wird gekennzeichnet, ob man sich verbunden hat oder nicht.
Es werden auch einige Fehlerbehandlungen, wie z.B. wenn man keinen Port eingibt, gemacht.

Falls die Verbindung funktioniert hat, werden alle Karten als eine Liste auf der linken Seite unter "Gespeicherte Karten" aufgelistet.

Bei Anklicken werden auf der rechten Seite die genauen Daten, aber auch die gespeicherte Karte anschließend angezeigt.

Dort wo die Karte angezeigt wird, kann man auch raus- bzw. reinzoomen. 
Man kann aber auch den Zoom auf 100% zurücksetzen.

## Backend-Verbindung

Im Viewer werden die Daten nur per /maps vom Backend geholt und diese Karten werden dann am Bildschirm angezeigt. 
Für gewünschte Karten wird per /maps/{Id} die einzelnen Kartendaten geholt.

## Rasterdaten

- -1 = unbekannt
- 0 = frei
- 100 = belegt

Um überhaupt die Rasterdaten anzeigen zu können, wird hier ein byte-array für die einzelnen Pixel verwendet und per Schleife basierend auf die entsprechenden Farben eingefügt.

Falls 100 gegeben ist, wird die Farbe dann zu Grau. Bei 0 zu weiß und bei -1 zu schwarz.


## Verwendete Technologien

- C#