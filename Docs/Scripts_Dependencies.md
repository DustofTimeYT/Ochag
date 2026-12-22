# Scripts (Dependencies)

```mermaid
flowchart TD
    BossEnemy["BossEnemy"]
    Camera["Camera"]
    Character["Character"]
    Combat["Combat"]
    CommonEnemy["CommonEnemy"]
    Editor["Editor"]
    Entity["Entity"]
    Factories["Factories"]
    Installers["Installers"]
    Props["Props"]
    Spawners["Spawners"]
    Spawning["Spawning"]
    Utils["Utils"]
    Weapon["Weapon"]
    BossEnemy --> Entity
    BossEnemy --> Utils
    Character --> BossEnemy
    Character --> Combat
    Character --> Entity
    CommonEnemy --> BossEnemy
    CommonEnemy --> Entity
    Entity --> Combat
    Factories --> Spawning
    Props --> Combat
    Spawners --> Props
    Spawners --> Spawning
    Weapon --> Utils
```
