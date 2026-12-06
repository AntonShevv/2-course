#include "Lab4.h"

using namespace std;

int main()
{
    setlocale(LC_CTYPE, "Russian");
    FloydAlgorithm();
    Print();
    return 0;
}

void FloydAlgorithm(void)
{
    for (size_t m = 0; m < N; m++)
    {
        for (size_t i = 0; i < N; i++)
        {
            for (size_t j = 0; j < N; j++)
            {
                if (D[i][j] > D[i][m] + D[m][j])
                {
                    D[i][j] = D[i][m] + D[m][j];
                    S[i][j] = S[i][m];
                }
            }
        }
    }
}

void Print()
{
    cout << "Матрица кратчайшших путей " << endl;

    for (size_t i = 0; i < N; i++)
    {
        for (size_t j = 0; j < N; j++)
        {
            cout << ' ' << D[i][j] << ' ';
        }
        cout << endl;
    }

    cout << endl;
    cout << "Матрица промежуточных вершин " << endl;

    for (size_t i = 0; i < N; i++)
    {
        for (size_t j = 0; j < N; j++)
        {
            cout << ' ' << S[i][j] << ' ';
        }
        cout << endl;
    }

}
