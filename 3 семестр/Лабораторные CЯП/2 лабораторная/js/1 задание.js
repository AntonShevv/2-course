function basicOperation(operation, value1, value2) {
    let result;

    switch (operation) {
        case '+':
            result = value1 + value2;
            break;
        case '-':
            result = value1 - value2;
            break;
        case '*':
            result = value1 * value2;
            break;
        case '/':
            if (value2 == 0) {
                alert("Нельзя делить на 0");
                break;
            } else{
                result = value1 / value2;
                break;
            }
        default:
            alert("Некорректная операция")
    }

    return result;
}

let result = basicOperation('+', 10, 5);

alert(result);
