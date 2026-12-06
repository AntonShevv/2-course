#include <iostream>
#include <string>
#include "Windows.h"

using namespace std;

struct Products 
{
    string name;
    int weight;
    double price;
};

int main() 
{
    SetConsoleCP(1251);
    SetConsoleOutputCP(1251);

    int N;
    cout << "Введите вместимость рюкзака (вес): ";
    cin >> N;

    if (N <= 0) 
    {
        cout << "Некорректная вместимость рюкзака" << endl;
        return 1;
    }

    int itemCount;
    cout << "Введите количество предметов: ";
    cin >> itemCount;

    if (itemCount <= 0) 
    {
        cout << "Некорректное количество предметов" << endl;
        return 1;
    }

    Products* products = new Products[itemCount];

    for (int i = 0; i < itemCount; i++) 
    {
        cin.ignore();
        cin.clear();
        cout << "Введите название " << i + 1 << "-го товара: ";
        getline(cin, products[i].name);

        cout << "Введите вес " << i + 1 << "-го товара: ";
        cin >> products[i].weight;

        if (products[i].weight <= 0) {
            cout << "Некорректный вес товара" << endl;
            delete[] products;
            return 1;
        }

        cout << "Введите стоимость " << i + 1 << "-го товара: ";
        cin >> products[i].price;

        if (products[i].price <= 0) {
            cout << "Некорректная стоимость товара" << endl;
            delete[] products;
            return 1;
        }
    }

    double** D = new double* [N + 1];

    for (int w = 0; w <= N; w++) 
    {
        D[w] = new double[itemCount + 1];
        for (int i = 0; i <= itemCount; i++) 
        {
            D[w][i] = 0;
        }
    }

    for (int i = 1; i <= itemCount; i++) 
    {
        for (int currentWeight = 0; currentWeight <= N; currentWeight++)
        {
            if (products[i - 1].weight <= currentWeight)
            {
                D[currentWeight][i] = max(D[currentWeight][i - 1], D[currentWeight - products[i - 1].weight][i - 1] + products[i - 1].price);
            }
            else 
            {
                D[currentWeight][i] = D[currentWeight][i - 1];
            }
        }
    }

    cout << "\nМаксимальная стоимость предметов: " << D[N][itemCount] << endl;
    cout << "Выбранные предметы:\n";

    int currentWeight = N;

    for (int i = itemCount; i > 0 && currentWeight > 0; i--)
    {
        if (D[currentWeight][i] != D[currentWeight][i - 1])
        {
            cout << "Название товара " << products[i - 1].name << endl;
            cout << "Вес " << products[i - 1].weight << endl;
            cout << "Цена " << products[i - 1].price << endl;
            currentWeight -= products[i - 1].weight;
        }
    }

    delete[] products;

    for (int w = 0; w <= N; w++) 
    {
        delete[] D[w];
    }
    delete[] D;

    return 0;
}
