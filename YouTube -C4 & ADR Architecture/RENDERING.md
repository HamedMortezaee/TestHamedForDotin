# Rendering

SVG previews are generated from the supplied model with Graphviz; the failure sequence is drawn as SVG. PlantUML itself was unavailable, so its syntax was not validated by its renderer. To regenerate using PlantUML, install Java and PlantUML with its C4 standard library, then run from the project directory:

```sh
plantuml -tsvg -o ../diagrams plantuml/*.puml
```
