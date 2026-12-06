// 1 задание
console.log("1 задание");
const person = {
    name: "Dima",
    years: 19,

    greet() {
        return `Приветствуем ${this.name}`;
    },

    ageAfterYears(years) {
        return `Текущий возраст ${this.years + years}`;
    }
};

console.log(person.ageAfterYears(5));
console.log(person.greet());

// 2 задание
console.log("2 задание");
const Car1 = {
    model: "Audi",
    year: "2002",

    getInfo() {
        return `${this.model} ${this.year}`;
    }
}

console.log(Car1.getInfo());

// 3 задание
console.log("3 задание");
function Book(title, author) {
    this.title = title;
    this.author = author;

    this.getTitle = function () {
        return `Название книги ${this.title}`;
    }

    this.getAuthor = function () {
        return `Автор ${this.author}`;
    }
}

const book = new Book("Война и мир", "Лев Николаевич Толстой");

console.log(book.getAuthor());
console.log(book.getTitle());


// 4 задание
console.log("4 задание");
const Team = {
    players: ["Dima", "Anton", "Sasha"],

    getInfo() {
        this.players.forEach((player) => {
            console.log(`Игрок с именем ${player}`)
        }
        )
    }
}

Team.getInfo();

// 5 задание
console.log("5 задание");
const counter = (function () {
    return {
        count: 0,

        increment() {
            this.count++;
            return this.count;
        },

        decrement() {
            this.count--;
            return this.count;
        },

        getCount() {
            return `Текущее значение равно ${this.count}`;
        }
    };
})();

console.log(counter.increment()); // 1
console.log(counter.increment()); // 2
console.log(counter.decrement()); // 1
console.log(counter.getCount());  // 1

// 6 задание
console.log("6 задание");
const Item = {
    price: 150,
};

Object.defineProperty(Item, 'price', {
    value: 150,
    writable: true,
    configurable: true,
});

Item.price = 250;
console.log(Item);

delete Item.price;
console.log(Item);

Object.defineProperty(Item, 'price', {
    value: 150,
    writable: false,
    configurable: false,
});


Item.price = 200;
console.log(Item.price);

delete Item.price;
console.log(Item);

// 7 задание
console.log("7 задание");
const circle = {
    _radius: 1,

    get getSquare() {
        return Math.PI * Math.pow(this._radius, 2);
    },

    get Radius() {
        return `Текущий радиус: ${this._radius}`;
    },

    set Radius(value) {
        if (value > 0) {
            this._radius = value;
        }
        else {
            console.log("Радиус должен быть положительным");
        }
    }
}

console.log(circle.Radius);
circle.Radius = 3;
console.log(circle.Radius);
console.log(circle.getSquare);

// 8 задание
console.log("8 задание");
const Car = {
    make: "13",
    model: "Audi",
    year: 2002,
};

Object.defineProperties(Car, {
    make: {
        value: "13",
        writable: true,
        configurable: true,
    },
    model: {
        value: "Audi",
        writable: true,
        configurable: true,
    },
    year: {
        value: 2002,
        writable: true,
        configurable: true,
    },
});


Car.year = 1928;
console.log(Car);

delete Car.year;
console.log(Car);

Object.defineProperties(Car, {
    make: {
        value: "13",
        writable: false,
        configurable: false,
    },
    model: {
        value: "Audi",
        writable: false,
        configurable: false,
    },
    year: {
        value: 2002,
        writable: false,
        configurable: false,
    },
});

Car.model = "BMW";
console.log(Car.model);

delete Car.make;
console.log(Car);

// 9 задание
console.log("9 задание");
const numbers = [1, 2, 3];

Object.defineProperty(numbers, "sum", {
    get: function () {
        let sum = 0;

        this.forEach((num) => sum += num)
        return sum;
    },

    configurable: false,
})

console.log(numbers.sum);
numbers.sum = 13;
console.log(numbers.sum);


// 10 задание
console.log("10 задание");
const Rectangle = {
    width: 150,
    height: 200,

    get square() {
        return this.width * this.height;
    },

    get w() {
        return this.width;
    },
    set w(value) {
        this.width = value;
    },

    get h() {
        return this.height;
    },
    set h(value) {
        this.height = value;
    },
};

Rectangle.h = 20;
Rectangle.w = 10;

console.log(`Ширина равна ${Rectangle.w}`);
console.log(`Высота равна ${Rectangle.h}`);
console.log(`Площадь прямоугольника равна ${Rectangle.square}`);


console.log("11 задание");
const User = {
    firstName: "Anton",
    lastName: "Shev",

    get firstname() {
        return `Имя ${this.firstName}`;
    },

    get lastname() {
        return `Фамилия ${this.lastName}`;
    },

    get fullName() {
        return `${this.firstName} ${this.lastName}`;
    },

    set fullName(value) {
        const [first, last] = value.split(' ');
        this.firstName = first;
        this.lastName = last;
    },


};

console.log(User.firstname);
console.log(User.lastname);
console.log(`Полное имя: ${User.fullName}`);