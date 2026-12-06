#include "Lab10.h"


int main() {
    setlocale(LC_CTYPE, "Russian");
    srand(time(0));

    int numVertices, numIterations;
    float alpha, beta, initialPheromone;

    cout << "Введите количество городов ";
    validateInput(numVertices, "Введите положительное целое число");

    cout << "Введите количество итераций ";
    validateInput(numIterations, "Введите положительное целое число");

    cout << "Введите начальное значение феромонов ";
    validateInput(initialPheromone, "Введите положительное число");

    cout << "Введите значение альфа ";
    validateInput(alpha, "Введите положительное число");

    cout << "Введите значение бета ";
    validateInput(beta, "Введите положительное число");

    Graph graph(numVertices);
    graph.setRandomDistances();
    graph.printDistances();

    antAlgorithm(graph, numIterations, initialPheromone, alpha, beta);

    return 0;
}

int selectNextCity(const Graph& graph, const vector<bool>& visited, int currentCity, float alpha, float beta)
{
    float total = 0.0;
    vector<float> probabilities(graph.numVertices, 0.0);

    for (int i = 0; i < graph.numVertices; ++i)
    {
        if (!visited[i] && graph.distances[currentCity][i] > 0)
        {
            probabilities[i] = pow(graph.pheromones[currentCity][i], alpha) * pow(1.0 / graph.distances[currentCity][i], beta);
            total += probabilities[i];
        }
    }

    if (total == 0.0) return -1;

    for (float& prob : probabilities)
    {
        prob /= total;
    }

    float randValue = static_cast<float>(rand()) / RAND_MAX;
    float cumulativeProbability = 0.0;

    for (int i = 0; i < graph.numVertices; ++i)
    {
        if (!visited[i] && graph.distances[currentCity][i] > 0)
        {
            cumulativeProbability += probabilities[i];

            if (cumulativeProbability >= randValue)
            {
                return i;
            }
        }
    }

    return -1;
}

void updatePheromones(Graph& graph, const vector<vector<int>>& allPaths, const vector<int>& pathLengths, float p, float q)
{
    for (int i = 0; i < graph.numVertices; ++i)
    {
        for (int j = 0; j < graph.numVertices; ++j)
        {
            graph.pheromones[i][j] *= (1 - p);
        }
    }

    for (size_t k = 0; k < allPaths.size(); ++k)
    {
        float contribution = q / pathLengths[k];
        for (size_t i = 0; i < allPaths[k].size() - 1; ++i)
        {
            int u = allPaths[k][i];
            int v = allPaths[k][i + 1];
            graph.pheromones[u][v] += contribution;
            graph.pheromones[v][u] += contribution;
        }
    }
}

void antAlgorithm(Graph& graph, int numIterations, float initialPheromone, float alpha, float beta)
{
    int numAnts = graph.numVertices;
    vector<int> bestPath;
    int bestPathLength = numeric_limits<int>::max();
    const float k = 0.5;

    for (int i = 0; i < graph.numVertices; ++i)
    {
        for (int j = 0; j < graph.numVertices; ++j)
        {
            graph.pheromones[i][j] = initialPheromone;
        }
    }

    for (int iter = 1; iter <= numIterations; ++iter)
    {
        vector<vector<int>> allPaths(numAnts);
        vector<int> pathLengths(numAnts, 0);

        for (int ant = 0; ant < numAnts; ++ant)
        {

            vector<bool> visited(graph.numVertices, false);
            vector<int> path;
            int currentCity = rand() % graph.numVertices;
            path.push_back(currentCity);
            visited[currentCity] = true;

            while (path.size() < graph.numVertices)
            {
                int nextCity = selectNextCity(graph, visited, currentCity, alpha, beta);
                if (nextCity == -1) break;

                visited[nextCity] = true;
                path.push_back(nextCity);
                currentCity = nextCity;
            }

            path.push_back(path[0]);
            allPaths[ant] = path;

            int pathLength = 0;

            for (size_t i = 0; i < path.size() - 1; ++i)
            {
                pathLength += graph.distances[path[i]][path[i + 1]];
            }
            pathLengths[ant] = pathLength;

            if (pathLength < bestPathLength)
            {
                bestPathLength = pathLength;
                bestPath = path;
            }
        }

        updatePheromones(graph, allPaths, pathLengths, k, initialPheromone);

        cout << "\nНомер итерации " << iter << ":\n";
        cout << "Лучший маршрут ";
        for (int city : bestPath)
        {
            cout << city << " ";
        }
        cout << "\nРасстояние маршрута: " << bestPathLength << endl;
    }

    cout << "\nРезультат\n";
    cout << "Лучший найденный маршрут ";

    for (int city : bestPath)
    {
        cout << city << " ";
    }

    cout << "\nРасстояние маршрута " << bestPathLength << endl;
}



bool validateInput(float& value, const string& message)
{
    while (!(cin >> value) || value <= 0)
    {
        cout << "Ошибка ввода! " << message << ": ";
        cin.clear();
        cin.ignore(numeric_limits<streamsize>::max(), '\n');
    }

    return true;
}

bool validateInput(int& value, const string& message)
{
    while (!(cin >> value) || value <= 0)
    {
        cout << "Ошибка ввода! " << message << ": ";
        cin.clear();
        cin.ignore(numeric_limits<streamsize>::max(), '\n');
    }

    return true;
}