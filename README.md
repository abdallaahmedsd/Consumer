# 📦 Consumer Service (Sum × 2 API)

An ASP.NET Core Web API that consumes the **Provider Service** to get the sum of two numbers,  
then multiplies the result by 2 before returning it.  
Demonstrates microservice-to-microservice communication using `HttpClient`.

## 🚀 Features
- Accepts two integers via `POST /math/sum-multiply`
- Calls the **Provider Service** to calculate the sum
- Multiplies the sum by 2 and returns the final result

## 📌 Example Request
```http
POST /math/sum-multiply
Content-Type: application/json

{
  "number1": 5,
  "number2": 7
}
```

## 📌 Example Request
```json
{
  "result": 24
}
```
