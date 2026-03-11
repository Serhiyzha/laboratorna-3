#include <iostream>
#include "classi.h"

using namespace std;

int main()
{
	classi R1;
	classi R2("ZADACHA");
	classi R3(R2);
	R2 = R2 / R3;
	R2.show();
	R1 = R1 + R2 + R3;
	R1.show();
	return 0;
}