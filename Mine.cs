


string[,] InitGrid(int x, int y){
        string[,] Grid = new string[x, y];
  return Grid;
}

string[,] FillGrid(string[,] grid, int NumBombs){

    int CellsNum = grid.GetLength(0)*grid.GetLength(1);
    List<int> o = new List<int>();
    

    Random Place = new Random();

    for(int i=0; i<NumBombs; i++){
        int place = Place.Next(0, CellsNum-1);
        o.Add(place);
         }

         for(int j=0; j < grid.GetLength(0); j++){
             for(int k=0; k < grid.GetLength(1); k++){
              int pos = j * grid.GetLength(1) + k;
                if(o.Contains(pos)){
                    grid[j,k] = "b";
                }
                
            }
         }
         
         return grid;
         }
    
          string[,] CountBombs(string[,] grid){
               int numCase = 0;
               for(int j=0; j < grid.GetLength(0)-1; j++){
             for(int k=0; k < grid.GetLength(1)-1; k++){
                numCase = 0;
                if(grid[j,k] != "b" && j>0 && j<=grid.GetLength(0) && k>0 && k<=grid.GetLength(1) ) {
                    if(grid[j-1,k-1] == "b") { numCase++; }
                    if(grid[j-1,k] == "b") { numCase++; }
                    if(grid[j-1,k+1] == "b") { numCase++; }
                    if(grid[j,k-1] == "b") { numCase++; }
                    if(grid[j,k+1] == "b") { numCase++; }
                    if(grid[j+1,k-1] == "b") { numCase++; }
                    if(grid[j+1,k] == "b") { numCase++; }
                    if(grid[j+1,k+1] == "b") { numCase++; }
                    grid[j,k] = Convert.ToString(numCase);
                }
                else if(grid[j,k] != "b") {grid[j,k] = "0"; }
                }
            }
            return grid;
         }

          
      string[,] StartGrid(int x, int y){
        string[,] startgrid = new string[x,y];

        for(int j=0; j < startgrid.GetLength(0); j++){
             for(int k=0; k < startgrid.GetLength(1); k++){
            
               startgrid[j,k]= "■";
            }
            Console.Write("\n");
         }
         return startgrid;
      }

      string[,] RevealCase(string[,] gridRevealed, string[,] grid, int x){

               // Convert the input to coordinates
int numRows = grid.GetLength(0);
int numCols = grid.GetLength(1);
int row = (x - 1) / numCols;
int col = (x - 1) % numCols;
bool isBorder = row == 0 || col == 0 || row == grid.GetLength(0)-1 || col == grid.GetLength(1)-1;
// Retrieve the information from grid2
string info = gridRevealed[row, col];

// Update grid1
if(info == "0" && !isBorder) {
grid[row, col] = info;
grid = RevealCase(gridRevealed, grid, x-11);
grid = RevealCase(gridRevealed, grid, x-10);
grid = RevealCase(gridRevealed, grid, x-9);

    return grid; }
    else {grid[row, col] = info;} return grid;
      }

     
      string[,] startgrid = StartGrid(10,10);
      for(int j=0; j < startgrid.GetLength(0); j++){
             for(int k=0; k < startgrid.GetLength(1); k++){
            
               Console.Write(startgrid[j,k] + " ");
            }
            Console.Write("\n");
         }
    
      string[,] grid1 = InitGrid(10,10);
      string[,] grid2 = FillGrid(grid1,5);
      string[,] grid = CountBombs(grid2);

Console.WriteLine("press 1 to start: ");
    int win = Convert.ToInt32(Console.ReadLine());
while(win !=-1){
    Console.WriteLine("khyer win t3abaz : ");
    win = Convert.ToInt32(Console.ReadLine());


   RevealCase(grid, startgrid, win);

      for(int j=0; j < startgrid.GetLength(0); j++){
             for(int k=0; k < startgrid.GetLength(1); k++){
            
               Console.Write(startgrid[j,k] + " ");
            }
            Console.Write("\n");
         }
}