let lengthA = 45;
let widthA = 21;
let sideB = 5;
let areaA = lengthA * widthA;
let areaB = sideB * sideB;
let numberOfSquares = Math.floor(areaA / areaB);

console.log("Количество квадратов B, которые поместятся в четырехугольник A: " + numberOfSquares);
