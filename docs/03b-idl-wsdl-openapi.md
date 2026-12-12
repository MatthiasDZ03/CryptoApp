# Aufgabe 3 – IDL, WSDL und OpenAPI im Vergleich

## 1. Einleitung
Eine Schnittstellenbeschreibung ist ein Vertrag zwischen dem Anbieter eines Service und dessen Nutzern. Sie legt fest, welche Funktionen oder Ressourcen verfügbar sind, welche Daten übergeben werden und welche Antworten zu erwarten sind. Maschinenlesbare Beschreibungen erleichtern die Dokumentation, Code-Generierung und Überprüfung der Schnittstelle.

## 2. IDL (Interface Definition Language)
IDL bezeichnet eine Familie von Schnittstellenbeschreibungssprachen. Klassische Beispiele sind CORBA (Common Object Request Broker Architecture) der OMG und Microsoft COM (Component Object Model). Eine IDL definiert Methoden, Parameter, Rückgabewerte und Datentypen unabhängig von der Implementierungssprache. Daraus können Werkzeuge Code für Client und Server generieren. Ein moderner Ansatz mit demselben Grundgedanken ist Protocol Buffers bei gRPC: Die `.proto`-Datei beschreibt Nachrichten und entfernte Methodenaufrufe (RPC).

## 3. WSDL (Web Services Description Language)
WSDL ist eine XML-basierte Beschreibungssprache für Webservices, insbesondere SOAP-Webservices. SOAP ist ein Protokoll zum Austausch strukturierter XML-Nachrichten. WSDL 1.1 wurde 2001 als W3C Note veröffentlicht. Die zentralen Bestandteile sind `types` (Datentypen mittels XML Schema), `message` (Nachrichten), `portType` (Operationen), `binding` (konkretes Protokoll und Nachrichtenformat) und `service` (Endpunkte mit Adressen).

## 4. OpenAPI
OpenAPI (früher Swagger Specification) beschreibt HTTP-APIs, insbesondere REST-APIs, in JSON oder YAML. REST orientiert sich an Ressourcen, die über HTTP-Methoden angesprochen werden. Eine OpenAPI-3-Beschreibung enthält `info` (Metadaten), `paths` (Routen und Methoden), Parameter, `requestBody` (Anfrageinhalt), `responses` (Antworten mit Statuscodes) und `components/schemas` (wiederverwendbare Datenmodelle). In unserem Projekt wird sie mit Swashbuckle automatisch aus dem ASP.NET-Core-Code erzeugt. Details: [OpenAPI unseres Service](03-openapi.md).

## 5. Beispiel: Konto lesen
Die folgenden Ausschnitte stellen dieselbe fachliche Operation dar. CORBA, gRPC und SOAP sind gedachte Alternativen, nicht implementierte Services. Auch der OpenAPI-Ausschnitt ist eine gekürzte Illustration auf Basis unseres API-Vertrags, kein Export der tatsächlichen Spec. Das Kontomodell ist bewusst reduziert.

### IDL (CORBA)
```idl
module CryptoApp {
  struct Account {
    string id;
    string firstName;
    string lastName;
    double balance;
  };

  exception AccountNotFound {};

  interface AccountService {
    Account getAccount(in string id) raises (AccountNotFound);
  };
};
```

### IDL (Protocol Buffers / gRPC)
```proto
syntax = "proto3";
package cryptoapp;

service AccountService {
  rpc GetAccount (GetAccountRequest) returns (Account);
}

message GetAccountRequest {
  string id = 1;
}

message Account {
  string id = 1;
  string first_name = 2;
  string last_name = 3;
  double balance = 4;
}
```

### WSDL 1.1 (SOAP)
```xml
<definitions name="AccountService"
    targetNamespace="http://cryptoapp.example/account"
    xmlns="http://schemas.xmlsoap.org/wsdl/"
    xmlns:soap="http://schemas.xmlsoap.org/wsdl/soap/"
    xmlns:tns="http://cryptoapp.example/account"
    xmlns:xsd="http://www.w3.org/2001/XMLSchema">

  <types>
    <xsd:schema targetNamespace="http://cryptoapp.example/account">
      <xsd:element name="GetAccountRequest">
        <xsd:complexType><xsd:sequence>
          <xsd:element name="id" type="xsd:string"/>
        </xsd:sequence></xsd:complexType>
      </xsd:element>
      <xsd:element name="Account">
        <xsd:complexType><xsd:sequence>
          <xsd:element name="id" type="xsd:string"/>
          <xsd:element name="firstName" type="xsd:string"/>
          <xsd:element name="lastName" type="xsd:string"/>
          <xsd:element name="balance" type="xsd:decimal"/>
        </xsd:sequence></xsd:complexType>
      </xsd:element>
    </xsd:schema>
  </types>

  <message name="GetAccountInput">
    <part name="body" element="tns:GetAccountRequest"/>
  </message>
  <message name="GetAccountOutput">
    <part name="body" element="tns:Account"/>
  </message>

  <portType name="AccountPortType">
    <operation name="GetAccount">
      <input message="tns:GetAccountInput"/>
      <output message="tns:GetAccountOutput"/>
    </operation>
  </portType>

  <binding name="AccountSoapBinding" type="tns:AccountPortType">
    <soap:binding style="document" transport="http://schemas.xmlsoap.org/soap/http"/>
    <operation name="GetAccount">
      <soap:operation soapAction="http://cryptoapp.example/account/GetAccount"/>
      <input><soap:body use="literal"/></input>
      <output><soap:body use="literal"/></output>
    </operation>
  </binding>

  <service name="AccountService">
    <port name="AccountPort" binding="tns:AccountSoapBinding">
      <soap:address location="http://localhost:5219/soap/account"/>
    </port>
  </service>
</definitions>
```

### OpenAPI 3 (YAML)
```yaml
openapi: 3.0.1
info:
  title: AccountService
  version: v1
paths:
  /api/v1/accounts/{id}:
    get:
      summary: Konto lesen
      parameters:
        - name: id
          in: path
          required: true
          schema:
            type: string
            format: uuid
      responses:
        '200':
          description: OK
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/Account'
        '404':
          description: Not Found
components:
  schemas:
    Account:
      type: object
      properties:
        id:        { type: string, format: uuid }
        firstName: { type: string }
        lastName:  { type: string }
        balance:   { type: number, format: double }
```

Die IDL-Beispiele beschreiben einen Methodenaufruf, während OpenAPI eine Ressource und eine HTTP-Methode beschreibt. WSDL benötigt für dieses Beispiel mehr Text, weil Nachrichten, Bindung und Adresse getrennt definiert werden. OpenAPI bildet HTTP-Statuscodes wie 404 direkt ab; andere Ansätze können Fehler beispielsweise durch Exceptions oder SOAP Faults ausdrücken. Die `double`-Felder sind nur vereinfachte Beispiele; unser tatsächlicher AccountService verwendet C# `decimal` für Geldbeträge.

## 6. Vergleich
| Merkmal | IDL | WSDL | OpenAPI |
|---|---|---|---|
| Bedeutung | Interface Definition Language | Web Services Description Language | Früher Swagger Specification |
| Typischer Einsatz | CORBA, COM; modernes Beispiel: gRPC | SOAP-Webservices | REST-/HTTP-APIs |
| Format | Eigene Syntax, z. B. CORBA IDL oder .proto | XML | JSON oder YAML |
| Transport | Abhängig vom System, z. B. IIOP oder HTTP/2 bei gRPC | Häufig SOAP über HTTP | HTTP, häufig JSON-Nutzdaten |
| Beschreibung | Methoden und Typen | Nachrichten, Operationen, Bindungen, Endpunkte | Pfade, Methoden, Parameter, Schemas, Statuscodes |
| Lesbarkeit | Kompakt | Häufig ausführlich | Gut strukturiert |
| Vorgehen | Häufig contract-first | Häufig contract-first | Code-first oder contract-first |
| Einsatz heute | CORBA/COM in bestehenden Systemen; gRPC in modernen Systemen | Bestehende und weiterhin betriebene SOAP-Systeme | HTTP-Web-APIs |

Contract-first bedeutet, dass zuerst der Schnittstellenvertrag erstellt wird. Bei code-first wird die Beschreibung aus der Implementierung abgeleitet.

## 7. Fazit
OpenAPI passt zu unserer Crypto-Brokerage-Plattform, weil der AccountService REST-Endpunkte und JSON verwendet. Die Beschreibung macht die Schnittstelle für den Client nachvollziehbar und kann in Swagger UI dargestellt werden. IDL und WSDL wären für andere Kommunikationsmodelle geeignet, werden hier jedoch nicht eingesetzt.

## Quellen
- [OMG – IDL](https://www.omg.org/corba/omg_idl.htm)
- [Microsoft Learn – MIDL](https://learn.microsoft.com/en-us/windows/win32/midl/midl-start-page)
- [gRPC – Introduction](https://grpc.io/docs/what-is-grpc/introduction/)
- [Protocol Buffers – Language Guide](https://protobuf.dev/programming-guides/proto3/)
- [W3C – WSDL 1.1](https://www.w3.org/TR/2001/NOTE-wsdl-20010315)
- [OpenAPI Initiative – Specification 3.0.3](https://spec.openapis.org/oas/v3.0.3)
