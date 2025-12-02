# BlockScript

이 폴더에는 9x9 블록 게임의 펜토미노 블록 생성 및 상호작용, 그리드 생성, 게임 테스트 유틸리티, 그리고 전역 설정을 관리하는 C# 스크립트가 포함되어 있습니다.

## 파일 목록

### **`PentominoController.cs`**
펜토미노 블록을 생성하는 팩토리 역할을 하는 메인 컨트롤러입니다. 특정 위치와 스케일로 펜토미노를 생성하는 `GeneratePentomino` 메소드를 제공합니다. `HandleBlockClick` 메소드는 클릭된 펜토미노를 새로운 무작위 펜토미노로 교체하며, 스크립트 시작 시 자동으로 블록을 생성하지 않습니다. 블록의 크기와 간격에 대한 전역 `scale` 값은 `GameConfig`에서 가져옵니다.

### **`BlockPiece.cs`**
개별 펜토미노 블록 조각에 첨부되는 간단한 스크립트입니다. 사용자가 마우스로 블록을 클릭하는 이벤트를 감지하고, 클릭된 `BlockPiece` 인스턴스 자신을 `PentominoController`에 전달하도록 수정되었습니다.

### **`GridMaker.cs`**
지정된 행(row)과 열(col) 값에 따라 스프라이트 그리드를 생성합니다. 각 그리드 셀의 시각적 크기는 `spriteSize`로 개별 조절이 가능하며, 그리드 셀의 전체적인 크기와 간격은 `GameConfig`의 `globalScale` 값을 따릅니다.

### **`PentominoSlot.cs`**
`PentominoController`를 팩토리로 사용하여 펜토미노 블록을 배치할 슬롯 그리드를 생성합니다. `rows`와 `cols` 값으로 슬롯의 개수를 조절하며, `Set()` 및 `ClearSlots()` public 메소드를 제공합니다. 슬롯에 배치될 펜토미노의 크기는 `GameConfig`의 `globalScale`을 따릅니다.

### **`GameTester.cs`**
Unity의 즉시 모드 GUI (`OnGUI` 및 `GUILayout`) 시스템을 사용하여 테스트용 버튼들을 동적으로 생성합니다. 인스펙터에서 `layoutArea`, `buttonSize`, `fontSize`를 조절하여 버튼의 레이아웃과 외형을 설정할 수 있습니다. `ButtonTestEvent` 구조체를 통해 각 버튼의 이름과 연결된 `UnityEvent`를 정의합니다.

### **`GameConfig.cs`**
게임의 전역 설정값을 관리하는 싱글톤 스크립트입니다. `globalScale` 변수를 포함하며, `PentominoController`, `GridMaker`, `PentominoSlot`과 같은 다른 스크립트들이 이 중앙화된 스케일 값을 참조하도록 하여, 한 곳만 수정해도 전체 시스템에 영향을 미치도록 합니다.