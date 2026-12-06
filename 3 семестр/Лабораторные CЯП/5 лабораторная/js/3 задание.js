const obj = {
    x: 0,
    y: 0
};

let flag = true;

function* moveObject() {
    while (flag) {
        let input = prompt("Введите команду (влево - left, вправо - right, вверх - up, вниз - down):");

        switch (input) {
            case 'up':
                obj.y += 10;
                break;
            case 'down':
                obj.y -= 10;
                break;
            case 'right':
                obj.x += 10;
                break;
            case 'left':
                obj.x -= 10;
                break;
            default:
                console.log("Некорректная команда.");
                flag = false;
                
        }

        console.log(`Текущие координаты объекта: x=${obj.x}, y=${obj.y}`);
        yield obj;
    }
}

const move = moveObject();

function startMovement() {
    for (let i = 1; i <= 10; i++) {
        move.next();
    }
}

startMovement();
