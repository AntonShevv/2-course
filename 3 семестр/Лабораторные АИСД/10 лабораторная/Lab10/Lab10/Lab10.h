#pragma once
#include <iostream>
#include <vector>
#include <cstdlib>
#include <ctime>
#include <cmath>
#include <limits>
#include <iomanip>

using namespace std;

struct Graph {
    int numVertices;
    vector<vector<int>> distances;
    vector<vector<float>> pheromones;

    Graph(int n) : numVertices(n)
    {
        distances.resize(n, vector<int>(n, 0));
        pheromones.resize(n, vector<float>(n, 0.0));
    }

    void setRandomDistances() {
        for (int i = 0; i < numVertices; ++i)
        {
            for (int j = i + 1; j < numVertices; ++j)
            {
                distances[i][j] = rand() % 100 + 1;
                distances[j][i] = distances[i][j];
            }
        }
    }

    void printDistances() const {
        cout << "\nМатрица смежности\n";
        for (const auto& row : distances)
        {
            for (int value : row)
            {
                cout << setw(4) << value << " ";
            }
            cout << endl;
        }
    }
};

int selectNextCity(const Graph& graph, const vector<bool>& visited, int currentCity, float alpha, float beta);
void updatePheromones(Graph& graph, const vector<vector<int>>& allPaths, const vector<int>& pathLengths, float rho, float q);
void antAlgorithm(Graph& graph, int numIterations, float initialPheromone, float alpha, float beta);
bool validateInput(float& value, const string& message);
bool validateInput(int& value, const string& message);