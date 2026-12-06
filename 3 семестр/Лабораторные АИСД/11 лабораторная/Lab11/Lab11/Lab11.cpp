#include <iostream>
#include <vector>
#include <algorithm>
#include <ctime>
#include <unordered_set>
#include <iomanip> 

#define COUNT_OF_HUMAN 100
#define COUNT_OF_BOX 100

using namespace std;

constexpr int MAX_TRIES = 50;

void shuffleArray(vector<int>& array);
bool randomChoice(const vector<int>& boxes);
bool cycleChoice(const vector<int>& boxes);
void printResults(int random, int loop);
void algorithm(int countOfRounds);

int main()
{
    setlocale(LC_ALL, "Russian");
    srand(static_cast<unsigned>(time(nullptr)));

    int countOfRounds;

    cout << "Введите количество раундов ";
    while (!(cin >> countOfRounds) || countOfRounds <= 0)
    {
        cin.clear();
        cin.ignore(numeric_limits<streamsize>::max(), '\n');
        cerr << "Неверный ввод";
    }

    algorithm(countOfRounds);

    return 0;
}

void shuffleArray(vector<int>& array)
{
    for (int i = array.size() - 1; i > 0; i--)
    {
        int j = rand() % (i + 1);
        swap(array[i], array[j]);
    }
}

bool randomChoice(const vector<int>& boxes)
{
    for (int prisoner = 1; prisoner <= COUNT_OF_HUMAN; prisoner++)
    {
        unordered_set<int> openedBoxes;
        for (int i = 0; i < MAX_TRIES; i++)
        {
            int randomBox;
            do {
                randomBox = rand() % COUNT_OF_BOX;
            } while (openedBoxes.count(randomBox));

            openedBoxes.insert(randomBox);

            if (boxes[randomBox] == prisoner)
                break;
        }
        if (openedBoxes.size() == MAX_TRIES)
            return false;
    }
    return true;
}

bool cycleChoice(const vector<int>& boxes) {
    for (int prisoner = 1; prisoner <= COUNT_OF_HUMAN; prisoner++) 
    {
        int currentBox = prisoner - 1;
        int tries = 0;

        while (tries < MAX_TRIES)
        {
            if (boxes[currentBox] == prisoner)
            {
                break; 
            }
            currentBox = boxes[currentBox] - 1;
            tries++;
        }
        if (tries == MAX_TRIES)
            return false;
    }
    return true;
}


void algorithm(int countOfRounds)
{
    vector<int> boxes(COUNT_OF_BOX);
    int random = 0;
    int loop = 0;

    for (int round = 0; round < countOfRounds; round++)
    {
        for (int i = 0; i < COUNT_OF_BOX; i++)
        {
            boxes[i] = i + 1;
        }
        shuffleArray(boxes);

        if (randomChoice(boxes)) random++;
        if (cycleChoice(boxes)) loop++;

    }

    printResults(random, loop);
}


void printResults(int random, int loop)
{
    cout << "Случайный способ " << random << endl;
    cout << "Циклический спопособ " << loop << endl;
}
