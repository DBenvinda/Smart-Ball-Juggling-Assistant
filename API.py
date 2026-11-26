# Importa as bibliotecas necessarias
from flask import Flask, request, jsonify  # Flask para criar a API, request para obter dados do cliente e jsonify para a resposta JSON
import pyodbc  # Biblioteca para conectar a base de dados

# Variavel global para contar leituras
cod_reading = 0  

# Inicializa a aplicacao Flask
app = Flask(__name__)

# String de conexao com a base de dados SQL Server
CONN_STR = (
    "DRIVER={SQL Server};"
    "SERVER=DIOGOBENVINDA;"  # Nome ou IP do servidor SQL
    "DATABASE=smart_ball;"  # Nome da base de dados
    "Trusted_Connection=yes;"  
)

# Funcao para verificar a sessao mais recente na tabela tbl_sessions
def verify_tbl_sessions():
    with pyodbc.connect(CONN_STR) as conn:  # Estabelece a conexao com a base de dados
        with conn.cursor() as cursor:  # Cria um cursor para executar consultas SQL
            # Obtem o ultimo registro da tabela tbl_sessions
            query = "SELECT TOP 1 cod_session, FLG_ongoing FROM tbl_sessions ORDER BY cod_session DESC"
            cursor.execute(query)
            result = cursor.fetchone()  # Obtem um unico resultado
            

    # Extrai os valores retornados pela consulta
    cod_session, FLG_ongoing = result  
    
    return cod_session, FLG_ongoing  

# Define uma rota da API para receber dados via POST
@app.route('/receive_data', methods=['POST'])
def receive_data():
    global cod_reading  # Permite modificar a variavel global dentro da funcao
    Cod_session, FLG_ongoing = verify_tbl_sessions()  # Obtem a sessao mais recente
    
    
    if FLG_ongoing == True:
        try:
            cod_reading += 1  # Incrementa o contador de leituras
            
            # recebe os dados enviados pelo cliente no formato JSON
            data = request.get_json()
            aceX = data.get('aceX')  
            aceY = data.get('aceY')  
            aceZ = data.get('aceZ')  
            timestamp = data.get('timestamp')  

            # Conecta a base de dados e insere os dados recebidos
            with pyodbc.connect(CONN_STR) as conn:
                with conn.cursor() as cursor:
                    query = "INSERT INTO tbl_readings (cod_session, cod_reading, aceX, aceY, aceZ, timestamp) VALUES (?,?,?,?,?,?)"
                    cursor.execute(query, (Cod_session, cod_reading, aceX, aceY, aceZ, timestamp))
                    conn.commit()  # Confirma a insercao dos dados

            print("Data entered successfully!")  
            
            # Retorna uma resposta JSON confirmando o sucesso da operacao que pode ser lida no serial monitor do codigo arduino
            return jsonify({"message": "Dados recebidos e armazenados com sucesso!"}), 20  
                    
        except pyodbc.Error as e:
            # Captura erros relacionados com a base de dados
            print(f"Erro na base de dados: {e}")
            return jsonify({"error": "Erro ao acessar a base de dados"}), 500
        except Exception as e:
            # Captura erros gerais
            print(f"Erro geral: {e}")
            return jsonify({"error": str(e)}), 500
    else:# Se a sessao nao estiver ativa, os dados sao descartados
        
        cod_reading = 0  # Reinicia o contador de leituras
        print("wasted data")  # Mensagem de aviso no console
        return jsonify({"message": "wasted data"}), 200  # Responde com status 200 (OK)

# Verifica se o script esta sendo executado diretamente
if __name__ == '__main__':
    print("Registered routes:")  
    print(app.url_map)  # Exibe as rotas registadas na aplicacao
    app.run(host='0.0.0.0', port=5000, debug=True)  # Inicia o servidor Flask na porta 5000
    
