# HEXLINE | Unity 6 tactical puzzle

Collect two relays and extract in 16 moves. A laser tile that is safe now can become lethal on the next beat. Wait on your ship to change the phase or spend that turn moving.

## Play
Drop HexlineGame.cs and RelayBoard.cs into Assets in a Unity 6 project with IMGUI enabled. Attach HexlineGame to an empty GameObject in a blank scene and press Play. Keep RelayTest.cs outside Assets.

Click a blue neighbor to move. Red X marks a tile that fires on arrival. Select Show Next Move for a yellow hint. Restart resets the board.

## Design
The MonoBehaviour draws the board and handles clicks. RelayBoard has no engine dependencies. Axial coordinates give each interior cell six neighbors plus the wait action. A move costs one turn regardless of direction.

A shortest path to one relay can leave too little time for extraction. The hint search solves the entire remaining objective. Breadth-first search tracks 35 positions, four relay masks and two laser phases. At most 280 distinct states need expansion. An earlier visit dominates a later one only when all three match. The search runs on demand.

## Reproduce the checks
From a Developer Command Prompt run `csc RelayTest.cs RelayBoard.cs` then `RelayTest.exe`. The test checks edge wrapping, walls, unsafe waits, a complete win and a timeout. The winning route takes 15 moves, leaving one spare.

The scripts compiled with Unity 6000.7.1f1's bundled Roslyn compiler against its engine assemblies and .NET 10 references. Standalone rule checks passed. Editor import, input and rendering still need a Play Mode check.
