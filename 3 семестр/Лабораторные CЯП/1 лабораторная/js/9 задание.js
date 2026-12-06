let numberOfDay = parseInt(prompt("Введите номер дня недели (1-7)", ''));

function getNameOfDayArray(dayNumber) {
    const arr = ['пн', 'вт', 'ср', 'чт', 'пт', 'сб', 'вс'];

    if (dayNumber >= 1 && dayNumber <= 7) {
        return arr[dayNumber - 1];
    } else {
        return "Некорректный номер дня!";
    }
}

function getNameOfDayObject(dayNumber) {
    const obj = {
        1: "пн",
        2: "вт",
        3: "ср",
        4: "чт",
        5: "пт",
        6: "сб",
        7: "вс",
    };
    return obj[dayNumber] || "Некорректный номер дня!";
}

alert("Через массив: " + getNameOfDayArray(numberOfDay));
alert("Через объект: " + getNameOfDayObject(numberOfDay));


