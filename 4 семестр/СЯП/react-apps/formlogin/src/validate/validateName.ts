function validateName(name: string): string {
    const nameRegex:RegExp = /^[a-zA-Zа-яА-Я\s]+$/;

    if (name.length === 0) {
        return 'Имя обязательно';
    }
    if (!nameRegex.test(name)) {
        return "Имя должно содержать только буквы и пробелы";
    }
    if (name.length < 2) {
        return 'Длина имени должна быть больше 2 символов';
    }
    if (name.length > 50) {
        return 'Длина имени должна быть меньше 50 символов';
    }

    return '';
}


export default validateName;
