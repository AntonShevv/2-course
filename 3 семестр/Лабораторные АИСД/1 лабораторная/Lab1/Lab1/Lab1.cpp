#include <iostream>
#include <chrono>

using namespace std;
using namespace chrono;

void Hanoi(int n, int i, int addition, int k, int& steps) {
	if (n == 1) {
		cout << "Переместить диск 1 с позиции " << i << " на " << k << endl;
		steps++;
	}
	else {
		Hanoi(n - 1, i, k, addition, steps);
		cout << "Переместить диск " << n << " с позиции " << i << " на " << k << endl;
		steps++;
		Hanoi(n - 1, addition, i, k, steps);
	}
}

int main() {
	setlocale(LC_CTYPE, "Russian");
	int n;
	int start;
	int end;
	int steps = 0;

	cout << "Введите количество дисков ";
	cin >> n;

	if (n <= 0) {
		cout << "Число дисков не может быть меньше или равном 0" << endl;
		return 1;
	}

	cout << "Введите номер начального стержня (1, 2 или 3) ";
	cin >> start;

	if (start < 1 || start > 3) {
		cout << "Номер стержня может быто только в диапазоне от 1 до 3" << endl;
		return 1;
	}

	cout << "Введите номер конечного стержня (1, 2 или 3) ";
	cin >> end;

	if (end < 1 || end > 3) {
		cout << "Номер стержня может быто только в диапазоне от 1 до 3" << endl;
		return 1;
	}

	if (start == end) {
		cout << "Номера начальной и конечного стержня не могут быть одинаковы" << endl;
		return 1;
	}

	auto start_time = high_resolution_clock::now();

	Hanoi(n, start, 6 - start - end, end, steps);

	auto end_time = high_resolution_clock::now();
	auto duration = duration_cast<milliseconds>(end_time - start_time);

	cout << "Время выполнения алгоритма " << duration.count() << " миллисекунд" << endl;
	cout << "Количество шагов " << steps << endl;

	return 0;
}