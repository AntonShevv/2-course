const Figure = {
    init(color) {
        this.color = color;
    },
    getColor() {
        return this.color;
    }
};

const Square = {
    __proto__: Figure,
    init(color, size) {
        Figure.init.call(this, color); 
        this.size = size;            
    }
};

const Circle = {
    __proto__: Figure,
    init(color, radius) {
        Figure.init.call(this, color); 
        this.radius = radius;       
    }
};

const Triangle = {
    __proto__: Figure,
    init(color, lineCount = 0) {
        Figure.init.call(this, color); 
        this.lineCount = lineCount; 
    }
};

const largeYellowSquare = Object.create(Square);
largeYellowSquare.init("желтый", "большой");

const smallYellowSquare = Object.create(Square);
smallYellowSquare.init("желтый", "маленький");

const whiteCircle = Object.create(Circle);
whiteCircle.init("белый", "большой");

const greenCircle = Object.create(Circle);
greenCircle.init("зелёный", "большой");

const triangleWithLine = Object.create(Triangle);
triangleWithLine.init("белый", 1);

const triangleWithThreeLines = Object.create(Triangle);
triangleWithThreeLines.init("белый", 3);

console.log("Зеленый круг цвет:", greenCircle.getColor());
console.log("Зеленый круг радиус:", greenCircle.radius); 
console.log("Треугольник с тремя линиями цвет:", triangleWithThreeLines.getColor()); 
console.log("Количество линий у треугольника с тремя линиями:", triangleWithThreeLines.lineCount); 
console.log("Собственный цвет маленького квадрата:", smallYellowSquare.hasOwnProperty("color"));