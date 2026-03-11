#include "classi.h"

void classi::show()
{
	cout << value << endl;
}
int classi::length()
{
	return value.length();
}
classi::classi(string s)
{
	value = s;
}
classi::classi(const classi& c)
{
	value = c.value;
}
classi classi::operator+(classi b)
{
	return classi(value + b.value);
}
classi classi::operator/(classi b)
{
	string res = "";
	for (int i = 0; i < value.length(); i++)
	{
		if (i % 2 == 0)
			res += value[i];
	}
	return classi(res);
}