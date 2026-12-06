#include "Lab5.h"

using namespace std;

int main()
{
    setlocale(LC_CTYPE, "Russian");

    int num = GetCyclomaticNumber(16, 8);

    cout << "Цикломатическое число = " << num << endl;

    int start;

    cout << "Введите стартовую вершину (от 1 до 8) " << endl;
    cin >> start;

    if (start <= 0 || start > 8)  
    {
        cout << "Некорректная вершина " << endl;
        return 0;
    }

    PrimAlgorithm(start - 1);

    KaskalAlgorithm();

    return 0;
}

void PrimAlgorithm(int start)
{
    int min = INT_MAX; 
    int countOfEdge = 0;
    int numberOfRow = 0;
    int numberOfCol = 0;
    int totalWeight = 0; 
    bool visited[N] = { false }; 
    visited[start] = true;

    cout << "Алгоритм Прима " << endl;

    while (countOfEdge < N - 1) {
        min = INT_MAX;
        for (int i = 0; i < N; i++) {
            if (visited[i]) {
                for (int j = 0; j < N; j++) {
                    if (!visited[j] && graph[i][j] && graph[i][j] < min) {
                        min = graph[i][j];
                        numberOfRow = i;
                        numberOfCol = j;
                    }
                }
            }
        }

        cout << "{" << (numberOfRow + 1) << ", " << (numberOfCol + 1) << "} " << "вес ребра = " << graph[numberOfRow][numberOfCol] << endl;

        totalWeight += graph[numberOfRow][numberOfCol];
        visited[numberOfCol] = true;
        countOfEdge++;
    }

    cout << "Суммарная длина минимального остовного дерева для алгоритма Прима = " << totalWeight << endl;
    cout << endl;
}

void KaskalAlgorithm()
{
    int min;
    int edgesCount = 0;
    int totalWeight = 0;

    cout << "Алгоритм Краскала " << endl;

    for (int i = 0; i < N; i++) {
        visited[i] = i;
    }

    while (edgesCount < N - 1) {
        min = INT_MAX;
        int indexFirst = -1;
        int indexSecond = -1;

        for (int i = 0; i < N; i++) {
            for (int j = 0; j < N; j++) {
                if (findConnectedComponent(i) != findConnectedComponent(j) && graph[i][j] && graph[i][j] < min) {
                    min = graph[i][j];
                    indexFirst = i;
                    indexSecond = j;
                }
            }
        }


        if (indexFirst != -1 && indexSecond != -1) {
            merge(indexFirst, indexSecond);
            edgesCount++;
            totalWeight += min;
            cout << "{" << (indexFirst + 1) << ", " << (indexSecond + 1) << "} " << "вес ребра = " << min << endl;
        }
    }
    cout << "Суммарная длина минимального остовного дерева для алгоритма Краскала = " << totalWeight << endl;
    cout << endl;
}

int GetCyclomaticNumber(int v, int h)
{
    return v - h + 1;
}

int findConnectedComponent(int z)
{
    while (visited[z] != z) {
        z = visited[z];
    }
    return z;
}

void merge(int i, int j)
{
    int a = findConnectedComponent(i);
    int b = findConnectedComponent(j);
    visited[a] = b;
}