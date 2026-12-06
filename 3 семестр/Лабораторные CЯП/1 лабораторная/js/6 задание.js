let russianLanguageExam = parseInt(prompt("Введите оценку по русскому (от 1 до 10)", ''), 10);
let mathExam = parseInt(prompt("Введите оценку по математике (от 1 до 10)", ''), 10);
let englishLanguageExam = parseInt(prompt("Введите оценку по английскому (от 1 до 10)", ''), 10);

if (russianLanguageExam >= 4 && mathExam >= 4 && englishLanguageExam >= 4) {
    alert("Вас перевели на следующий курс");
} else if (russianLanguageExam < 4 && mathExam < 4 && englishLanguageExam < 4) {
    alert("Вас отчисляют");
} else {
    alert("У вас пересдача");
}

