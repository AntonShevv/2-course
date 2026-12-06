class Sudoku {
  constructor() {
    this.originalBoard = this.createEmptyBoard();
    this.currentBoard = this.cloneGrid(this.originalBoard);
  }

  createEmptyBoard() {
    const board = [];
    for (let i = 0; i < 9; i++) {
      const row = [];
      for (let j = 0; j < 9; j++) {
        row.push(0);
      }
      board.push(row);
    }
    return board;
  }

  cloneGrid(grid) {
    return grid.map(row => [...row]);
  }

  resetGame() {
    this.currentBoard = this.cloneGrid(this.originalBoard);
    console.log("Игровое поле сброшено.");
  }

  isRowValid(rowIndex) {
    const row = this.currentBoard[rowIndex];
    const seen = new Set();

    for (let num of row) {
      if (num !== 0 && seen.has(num)) {
        return false;
      }

      seen.add(num);
    }

    return true;
  }

  isColumnValid(colIndex) {
    const seen = new Set();

    for (let row = 0; row < 9; row++) {
      const num = this.currentBoard[row][colIndex];

      if (num !== 0 && seen.has(num)) {
        return false;
      }

      seen.add(num);
    }

    return true;
  }

  isSquareValid(squareIndex) {
    const seen = new Set();
    const startRow = Math.floor(squareIndex / 3) * 3;
    const startCol = (squareIndex % 3) * 3;

    for (let row = startRow; row < startRow + 3; row++) {
      for (let col = startCol; col < startCol + 3; col++) {
        const num = this.currentBoard[row][col];
        if (num !== 0 && seen.has(num)) {
          return false;
        }

        seen.add(num);
      }
    }

    return true;
  }

  validateSudoku() {
    let isValid = true;

    for (let i = 0; i < 9; i++) {
      if (!this.isRowValid(i)) {
        console.log(`Ошибка в строке ${i + 1}`);
        isValid = false;
      }

      if (!this.isColumnValid(i)) {
        console.log(`Ошибка в столбце ${i + 1}`);
        isValid = false;
      }

      if (!this.isSquareValid(i)) {
        console.log(`Ошибка в квадрате ${i + 1}`);
        isValid = false;
      }

    }

    return isValid;
  }

  generateSudoku() {
    const numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9];

    const fillGrid = (row, col) => {
      if (row === 9) {
        return true;
      }

      if (col === 9) {
        return fillGrid(row + 1, 0);
      }

      for (let num of this.shuffleArray(numbers)) {
        if (this.canPlaceNumber(row, col, num)) {
          this.currentBoard[row][col] = num;

          if (fillGrid(row, col + 1)) {
            return true;
          }
          this.currentBoard[row][col] = 0;
        }
      }
      return false;
    };

    this.resetGame();

    let startRow = 0;
    let startCol = 0;

    fillGrid(startRow, startCol);
    console.log("Игровое поле сгенерировано.");
  }

  canPlaceNumber(row, col, num) {
    for (let i = 0; i < 9; i++) {
      if (
        this.currentBoard[row][i] === num ||
        this.currentBoard[i][col] === num ||
        this.currentBoard[
        Math.floor(row / 3) * 3 + Math.floor(i / 3)
        ][Math.floor(col / 3) * 3 + (i % 3)] === num
      ) {
        return false;
      }
    }
    return true;
  }

  shuffleArray(array) {
    for (let i = array.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [array[i], array[j]] = [array[j], array[i]];
    }
    return array;
  }

  printSudoku() {
    for (let row = 0; row < 9; row++) {
      console.log(this.currentBoard[row].map(cell => cell).join(' '));
    }
  }
}

const sudoku = new Sudoku();
sudoku.printSudoku();
sudoku.generateSudoku();
sudoku.validateSudoku();
sudoku.printSudoku();
