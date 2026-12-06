let expectedName = "Иван Иванович Иванов".toLowerCase();
let isCorrect = false;

do {
    let enteredName = prompt("Введите имя, отчество или полное ФИО преподавателя:").toLowerCase().trim();

    if (enteredName.includes(expectedName.split(' ')[0])) {
        alert("Введеные данные корректны");
        isCorrect = true;
    } else {
        alert("Неправильное имя!");
    }
} while (!isCorrect);

