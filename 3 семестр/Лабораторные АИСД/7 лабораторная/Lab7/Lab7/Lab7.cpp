#include <iostream>
using namespace std;

void main() {
    setlocale(LC_CTYPE, "Russian");
    int N;

    cout << "Введите размер последовательности: ";
    cin >> N;

    int* arr = new int[N];
    int* lengthArr = new int[N];
    int* pathArr = new int[N];

    for (int i = 0; i < N; i++)
    {
        cout << "Введите " << i + 1 << " элемент последовательности: ";
        cin >> arr[i];

        lengthArr[i] = 1;
        pathArr[i] = -1;
    }
    cout << endl;
    cout << "Сама последовательность : ";

    for (int i = 0; i < N; i++)
    {
        cout << arr[i] << ' ';
    }

    cout << endl;

    for (int i = 1; i < N; i++) 
    {
        for (int j = 0; j < i; j++) 
        {
            if (arr[i] > arr[j] && arr[i] - arr[j] == 1) 
            { 
                if (lengthArr[i] <= lengthArr[j])
                {
                    lengthArr[i] = lengthArr[j] + 1;
                    pathArr[i] = j;
                }
            }
        }
    }

    cout << "Массив длин наибольшей возрастающей подпоследовательности: ";
    for (int i = 0; i < N; i++)
    {
        cout << lengthArr[i] << " ";
    }
    cout << endl;

    cout << "Путь от вершине к вершине: ";
    for (int i = 0; i < N; i++)
    {
        cout << pathArr[i] << " ";
    }
    cout << endl;



    int maxLength = 0;
    int checkIndex = 0;

    for (int i = 0; i < N; i++)
    {
        if (lengthArr[i] > maxLength)
        {
            checkIndex = i;
            maxLength = lengthArr[i];
        }
    }
    cout << "Длина максимальной подпоследовательности: " << maxLength << endl;

    int result[100];
    for (int i = maxLength; i >= 0; i--)
    {
        result[i] = arr[checkIndex];
        checkIndex = pathArr[checkIndex];
    }

    cout << "Максимальная возрастающая подпоследовательность: ";
    for (int i = 1; i < maxLength + 1; i++)
    {
        cout << result[i] << " ";
    }
    delete[] arr;
    delete[] lengthArr;
    delete[] pathArr;
}
