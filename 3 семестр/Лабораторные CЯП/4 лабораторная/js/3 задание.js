let Basket = new Map([
    [112, { name: "Яблоко", count: 1, price: 20 }],
    [2422, { name: "Груша", count: 2, price: 20 }],
    [312, { name: "Апельсин", count: 1, price: 20 }],
    [45, { name: "Виноград", count: 1, price: 20 }]
]);

function Add(id, name, count, price) {
    if (Basket.has(id)) {
        console.log("Товар с таким айди уже есть");
    } else {
        Basket.set(id, { name: name, count: count, price: price });
        console.log(`Товар  был успешно добавлен `);
    }
}

function Remove(id) {
    if (Basket.has(id)) {
        Basket.delete(id);
        console.log("Товар удален");
    } else {
        console.log("Нет такого ключа");
    }
}

function RemoveName(nameNew) {
    let itemsToDelete = [];
    for (const [id, product] of Basket.entries()) {
        if (product.name === nameNew) {
            itemsToDelete.push(id);
        }
    }
    for (const id of itemsToDelete) {
        Basket.delete(id);
    }
    if (itemsToDelete.length > 0) {
        console.log(`Товары с названием "${nameNew}" удалены`);
    } else {
        console.log(`Товар с названием "${nameNew}" не найден`);
    }
}

function EditCount(id, newCount) {
    if (Basket.has(id)) {
        Basket.get(id).count = newCount;
        console.log("Количество товара изменено");
    } else {
        console.log("Нет такого айди");
    }
}

function EditPrice(id, newPrice) {
    if (Basket.has(id)) {
        Basket.get(id).price = newPrice;
        console.log("Стоимость товара изменена");
    } else {
        console.log("Нет такого айди");
    }
}

function GetSum() {
    let sum = 0;
    let position = 0;
    for (let item of Basket.values()) {
        position++;
        sum += item.price * item.count;
    }
    console.log("Общая стоимость товаров:", sum);
    console.log("Количество позиций:", position);
}

Add(500, "Персик", 2, 13);
Add(172, "Вишня", 3, 15);
Remove(500);
RemoveName("Яблоко");
EditPrice(45, 250);
EditCount(172, 1);

for (let vegetable of Basket.values()) {
    console.log(vegetable);
}

GetSum();