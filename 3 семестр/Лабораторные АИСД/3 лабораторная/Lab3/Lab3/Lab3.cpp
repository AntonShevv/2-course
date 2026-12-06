#include "Lab3.h"

using namespace std;

int main()
{
	setlocale(LC_CTYPE, "Russian");
    char startChar;
    cout << "Введите стартовую вершину (A-I) ";
    cin >> startChar;

    int start = toupper(startChar) - 'A' + 1;

    if (start <= 0 || start > N) {
        cout << "Некорректная стартовая вершина" << endl;
        return 1;
    }

	algorithmD(start);
	return 0;
}

void algorithmD(int start)
{
    int* distance = new int[N];

    for (size_t i = 0; i < N; i++)
    {
        distance[i] = INT_MAX;
    }

    distance[start - 1] = 0;

    bool* visited = new bool[N];

    for (size_t i = 0; i < N; i++)
    {
        visited[i] = false;
    }

    for (size_t i = 0; i < N - 1; i++)
    {
        int minIndex = getIndexMinDistance(distance, visited);

        if (minIndex == -1)
            break;

        visited[minIndex] = true;

        for (size_t j = 0; j < N; j++)
        {
            if (!visited[j] && graph[minIndex][j] && distance[minIndex] != INT_MAX && distance[minIndex] + graph[minIndex][j] < distance[j])
            {
                distance[j] = distance[minIndex] + graph[minIndex][j];
            }
        }
    }

    cout << "Кратчайшие расстояния от вершины " << start << endl;
    string str = { 'A','B','C','D','E','F','G','H','I' };
    for (size_t i = 0; i < N; i++)
    {
        cout << str[i] << " -> " << distance[i] << endl;
    }                       
}

int getIndexMinDistance(int* distance, bool* visited)
{
    int minDistance = INT_MAX;
    int minIndex = -1;

    for (int i = 0; i < N; i++)
    {
        if (!visited[i] && distance[i] <= minDistance)
        {
            minDistance = distance[i];
            minIndex = i;
        }
    }
    return minIndex;
}
