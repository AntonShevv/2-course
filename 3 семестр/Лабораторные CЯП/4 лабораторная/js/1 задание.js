const products = new Set();

function Add(product) {
    products.add(product);
    console.log(`Товар был успешно добавлен `);

}

function Del(product) {
    if (products.has(product)) {
        products.delete(product);
        console.log(`Товар был успешно удален `);
    } else {
        console.log(`Товар не найден`);
    }

}

function Check(product) {
    if (products.has(product)) {
        console.log(`Товар в наличии`)
    } else {
        console.log(`Товара нет`)
    }
}

function Count() {
    return products.size;
}

let banana = {
    name: 'Банан'
};

let orange = {
    name: 'Апельсин'
}

let watermelon = {
    name: 'Арбуз'
}

let apple = {
    name: 'Яблоко'
}

Add(banana);
Add(apple);
Add(watermelon);
Add(banana);
console.log(Count());
Del(banana);
Del(watermelon);
Add(orange)
console.log(Count());
Check(banana);
console.log(products);