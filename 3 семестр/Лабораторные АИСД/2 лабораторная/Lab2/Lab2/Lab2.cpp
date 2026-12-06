#include "Header.h"

using namespace std;

int main()
{
	setlocale(LC_CTYPE, "Russian");
	
	cout << "Матрица смежности графа " << endl;

	for (int i = 0; i < N; i++)
	{
		for (int j = 0; j < N; j++)
		{
			cout << " " << graph[i][j];
		}

		cout << endl;
	}
	cout << endl;
	
	cout << "Список ребер " << endl;

	int n = 11;
	int arr_1[11] = { 1,1,2,2,3,4,4,5,6,7,9 };
	int arr_2[11] = { 2,5,7,8,8,6,9,6,9,8,10 };

	for (int i = 0; i < n; i++)
	{
		cout  << arr_1[i] << "," << arr_2[i] << " и " << arr_2[i] << "," << arr_1[i] << endl;
	}
	cout << "\nСписок смежности " << endl;
	int Edges[10][10] =
	{	{2,5},
		{1,7,8},
		{8},
		{6,9},
		{1,6},
		{4,5,9},
		{2,8},
		{2,3,7},
		{4,6,10},
		{9}
	};

	for (int i = 0; i < N; i++)
	{
		cout << i + 1 << "->";

		for (int j = 0; j < N; j++)
		{
			if (Edges[i][j] == 0)
			{
				break;
			}
			cout << Edges[i][j] << " ";
		}
		cout << endl;
	}
	cout << endl;


	int start;
	cout << "Введите стартовую вершину ";
	cin >> start;

	if (start <= 0 || start > N)
	{
		cout << "Некорректная стартовая вершина" << endl;
		return 1;
	}


	cout << "Обход в глубину DFS ";
	DFS(start - 1);
	cout << endl;
	cout << "Обход в ширину BFS ";
	BFS(start - 1);
	cout << endl;

	cout << "О-большое для списка соединений" << endl;
	int v = 10; // вершины
	int e = 11; // ребра

	cout << "O = " << abs(v) + abs(e) << endl;

	cout << "О-большое для матрицы смежности" << endl;

	cout << "O = " << pow(abs(v),2) << endl;

	return 0;
}

void BFS(int start) {
	queue<int> q;
	bool* visited = new bool[N];
	for (int i = 0; i < N; i++) { visited[i] = false; }

	q.push(start);
	visited[start] = true;

	while (!q.empty()) {
		int view_cell = q.front();

		cout << view_cell + 1 << " "; 

		q.pop();

		for (int i = 0; i < N; i++) 
		{
			if (!visited[i] && graph[view_cell][i]) {
				q.push(i);
				visited[i] = true;
			}
		}
	}
}

void DFS(int start) {
	stack<int> s;
	bool* visited = new bool[N];
	for (int i = 0; i < N; i++) { visited[i] = false; }

	s.push(start);
	visited[start] = true;

	while (!s.empty()) {
		int view_cell = s.top();

		cout << view_cell + 1 << " "; 

		s.pop();

		for (int i = 0; i < N; i++) 
		{
			if (!visited[i] && graph[view_cell][i]) {
				s.push(i);
				visited[i] = true;
			}
		}
	}
}


