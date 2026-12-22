# Factories (Overview)

```mermaid
classDiagram
    class CharacterFactory
    class FactoryBase {
        <<abstract>>
    }
    class PropFactory
    FactoryBase <|-- CharacterFactory
    ICharacterFactory <|-- CharacterFactory
    FactoryBase <|-- PropFactory
    IPropFactory <|-- PropFactory
```
