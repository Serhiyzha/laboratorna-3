#pragma once
#include <iostream>
#include <string>
using namespace std;

class classi
{
private:
	string value;

public:
	void show();
	int length();
	classi(string s = "LABA");
	classi(const classi& c);
	classi operator+(classi b);
	classi operator/(classi b);
};