#include "DHT.h"

#define DHTPIN 2       // DHT11 Data pini
#define DHTTYPE DHT11  // Sensör tipi
DHT dht(DHTPIN, DHTTYPE);

const int trigPin = 9; // Ultrasonik Trig
const int echoPin = 10; // Ultrasonik Echo

void setup() {
  Serial.begin(9600);
  dht.begin();
  pinMode(trigPin, OUTPUT);
  pinMode(echoPin, INPUT);
}

void loop() {
  // Nem ve Sıcaklık Okuma
  float h = dht.readHumidity();
  float t = dht.readTemperature();

  // Mesafe Okuma
  long duration, distance;
  digitalWrite(trigPin, LOW);
  delayMicroseconds(2);
  digitalWrite(trigPin, HIGH);
  delayMicroseconds(10);
  digitalWrite(trigPin, LOW);
  duration = pulseIn(echoPin, HIGH);
  distance = (duration / 2) / 29.1;

  // Sensör hatası kontrolü
  if (isnan(h) || isnan(t)) {
     h = 0; t = 0;
  }

  // Veriyi paketleme (Format: ISI:24.5|NEM:45.0|MESAFE:120)
  Serial.print("ISI:");
  Serial.print(t);
  Serial.print("|NEM:");
  Serial.print(h);
  Serial.print("|MESAFE:");
  Serial.println(distance);

  // C# tarafını yormamak için 1 saniye bekleme
  delay(1000); 
}