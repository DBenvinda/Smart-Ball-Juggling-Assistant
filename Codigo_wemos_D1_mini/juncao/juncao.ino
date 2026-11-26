
#include <ESP8266WiFi.h>
#include <ESP8266HTTPClient.h>
#include <ArduinoJson.h>

//#include <Wire.h>
#include <Adafruit_MPU6050.h>
#include <Adafruit_Sensor.h>

Adafruit_MPU6050 mpu;

const char* ssid = "moto g(30)_9836";
const char* password = "dimebag123db";

// Configuração do servidor (Python Flask API)
const char* server = "http://192.168.132.182:5000/receive_data";  

WiFiClient client;  

void setup() {
  Serial.begin(115200);
  WiFi.begin(ssid, password);

  if (!mpu.begin()) {
    Serial.println("Falha ao iniciar o MPU6050!");
    while (1);
  }

  mpu.setAccelerometerRange(MPU6050_RANGE_8_G);
  mpu.setFilterBandwidth(MPU6050_BAND_21_HZ);// necessario para suavizar ruidos

  Serial.print("Conectando ao WiFi");
  while (WiFi.status() != WL_CONNECTED) {
    delay(1000);
    Serial.print(".");
  }
  Serial.println("\nConectado ao WiFi");
  
}

void loop() {
 
 float accel_current[3]; // Valores iniciais de aceleração
  getAcceleration(accel_current);
  send_data(accel_current,millis());
  delay(50);
}


void getAcceleration(float accel [3]) {
  
  sensors_event_t a, g, temp;  //sao precisos todos estes eventos do giroscopio e temperatura apesar de nao serem utilizados 
  mpu.getEvent(&a, &g, &temp); // porque getEvent pede sempre esses 3 parametros

  accel[0] = a.acceleration.x;
  accel[1] = a.acceleration.y;
  accel[2] = a.acceleration.z;
  
  }

void send_data(float accel[3],unsigned long timestamp){
if (WiFi.status() == WL_CONNECTED) {
    HTTPClient http;
    
   // Criação do documento JSON
    StaticJsonDocument<200> doc; 
    doc["aceX"] = accel[0];
    doc["aceY"] = accel[1];
    doc["aceZ"] = accel[2];
    doc["timestamp"] = timestamp;

    String payload;
    serializeJson(doc, payload);
    // Envia os dados para o servidor
    http.begin(client, server);
    http.addHeader("Content-Type", "application/json");  // Define o tipo de dado como JSON
    int httpResponseCode = http.POST(payload);

    if (httpResponseCode > 0) {
      String response = http.getString();
      Serial.println("Resposta do Servidor: " + response);
      
    } else {
      Serial.println("Erro ao enviar dados: " + String(httpResponseCode));
    }

    http.end();
  }
}



