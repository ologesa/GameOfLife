# GameOfLife
We simulate the game of life

# Naive implementation
Store the state of the game in a 2D byte array.
Iterate over the array and update the state of each cell based on the rules of the game.

# Vector implementation
Use SIMD to speed up the computation and store the state of the game in a 1D byte array.

# Packed bits implementation
Store the state of the game in a 1D array but pack 32 cells into a single uint32.

# Performance

| Method   | Mean     | Error    | StdDev   | Allocated |
|--------- |---------:|---------:|---------:|----------:|
| NaiveRun | 31.03 ms | 0.531 ms | 0.827 ms |         - |


# Display - raylib



