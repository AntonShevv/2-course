#include "Header.h"


int child = 0;
int populationSize = 0;
int evoCount = 0;
int mutationRate = 0;

int main() {
	setlocale(LC_CTYPE, "Russian");
	srand(time(NULL));

	cout << "Введите изначальный размер популяций ";
	cin >> populationSize;

	if (populationSize <= 0)
	{
		cout << "Некорректный ввод размера популяции " << endl;
		exit(0);
	}

	cin.clear();
	cin.ignore();
	cout << "Введите количество скрещиваний и потомков при скрещивании ";
	cin >> child;

	if (child <= 0)
	{
		cout << "Некорректный ввод размера популяции " << endl;
		exit(0);
	}

	cin.clear();
	cin.ignore();
	cout << "Введите показатель мутации (от 0 до 100) ";
	cin >> mutationRate;

	if (mutationRate < 0)
	{
		cout << "Некорректный ввод размера популяции " << endl;
		exit(0);
	}

	cin.clear();
	cin.ignore();
	cout << "Введите количество эволюций ";
	cin >> evoCount;

	if (evoCount <= 0)
	{
		cout << "Некорректный ввод размера популяции " << endl;
		exit(0);
	}

	cin.clear();
	cin.ignore();

	geneticAlgorthm(graph);
	return 0;
}

int getRandomNumber(int start, int end) {
	return start + rand() % (end - start);
}

string mutateGen(string genome)
{
	int number = rand() % 100;

	if (number < mutationRate)
	{
		while (true)
		{
			int gen1 = getRandomNumber(1, V);
			int gen2 = getRandomNumber(1, V);

			if (gen1 != gen2)
			{
				swap(genome[gen1], genome[gen2]);
				break;
			}
		}
	}

	return genome;
}


bool isRepeat(string str, char ch)
{
	for (int i = 0; i < str.size(); i++)
	{
		if (str[i] == ch)
		{
			return true;
		}

	}

	return false;
}

string createGenome() {
	string genome = "0";

	while (true) {
		if (genome.size() == V) {
			genome += genome[0];
			break;
		}

		int temp = getRandomNumber(1, V);

		if (!isRepeat(genome, (char)(temp + '0'))) {
			genome += (char)(temp + '0');
		}
	}

	return genome;
}

int getCostOfGenome(string genome)
{
	int result = 0;

	for (int i = 0; i < genome.size() - 1; i++) {
		if (graph[genome[i] - '0'][genome[i + 1] - '0'] == INT_MAX) 
		{
			return INT_MAX;
		}
		result += graph[genome[i] - '0'][genome[i + 1] - '0'];
	}

	return result;

}

void geneticAlgorthm(int graph[V][V])
{
	int currentEvol = 1;

	vector<struct InformationOfGen> population;
	struct InformationOfGen temp;


	for (int i = 0; i < populationSize; i++)
	{
		temp.genome = createGenome();
		temp.cost = getCostOfGenome(temp.genome);
		population.push_back(temp);
	}

	cout << endl;
	cout << "Стартовая популяция " << endl;
	cout << "Геном популяции и вес " << endl << endl;

	for (const auto& ind : population) {
		cout << ind.genome << " " << endl;
		cout << ind.cost << " " << endl;
		cout << endl;
	}

	cout << endl;

	sort(population.begin(), population.end(), [](const InformationOfGen& t1, const InformationOfGen& t2) {
		return t1.cost < t2.cost;
		});



	while (currentEvol <= evoCount)
	{
		cout << endl;
		cout << "Лучший геном " << population[0].genome;
		cout << ", его вес " << population[0].cost << endl << endl;

		vector<struct InformationOfGen> newPopulation;

		for (int i = 0; i < child; i++)
		{
			struct InformationOfGen p1 = population[i];

			while (true)
			{
				string newGen = mutateGen(p1.genome);
				struct InformationOfGen newGenome;
				newGenome.genome = newGen;
				newGenome.cost = getCostOfGenome(newGenome.genome);

				if (newGenome.cost <= population[i].cost)
				{
					newPopulation.push_back(newGenome);
					break;
				}
				else
				{
					newGenome.cost = INT_MAX;
					newPopulation.push_back(newGenome);
					break;
				}
			}
		}

		for (int i = 0; i < child; i++)
		{
			population.push_back(newPopulation[i]);
		}

		sort(population.begin(), population.end(), [](const InformationOfGen& t1, const InformationOfGen& t2) {
			return t1.cost < t2.cost;
			});


		for (int i = 0; i < child; i++)
		{
			population.pop_back();
		}

		cout << "Популяция " << currentEvol << " \n";
		cout << "Геном популяции и вес " << endl;

		for (const auto& ind : population) {
			cout << ind.genome << " " << endl;
			cout << ind.cost << " " << endl;
			cout << endl;
		}


		currentEvol++;
	}

	cout << endl;
	cout << "Лучший маршрут с текущими параметрами " << endl;
	cout << population[0].genome << endl;
	cout << population[0].cost;
	cout << endl;
}
