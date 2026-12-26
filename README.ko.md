# LIGClaw

**한국어** · [English](README.md)

> 로컬 우선 Windows AI 어시스턴트: WPF 데스크톱 호스트와 Node.js 사이드카를 사용자별·버전 관리되는 Named Pipe JSON-RPC로 연결합니다.

![Status](https://img.shields.io/badge/status-beta%20v0.6.0-orange)
![.NET](https://img.shields.io/badge/.NET-10%20(WPF)-512BD4)
![Node.js](https://img.shields.io/badge/Node.js-24-339933)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-0078D4)

통합 기준선은 **v0.6.0**이며 완전히 검증된 릴리스가 아닌 베타입니다. 신뢰할 수 있는 서명 체인이 있는 깨끗한 Windows 계정에서의 설치·로그인 시작·업그레이드·제거는 외부 릴리스 게이트로 남아 있고, Windows 10 배포는 하드웨어 검증을 기다립니다. [기능 감사](docs/WINDOWS_AGENT_CAPABILITY_AUDIT.md)가 구현·부분 구현·계획·후속 항목을 구분합니다.

## 주요 기능

- **상주 셸** — 단일 인스턴스 데스크톱 앱, 트레이 아이콘, 설정 가능한 빠른 호출 단축키(기본 `Ctrl + Alt + Space`), 선택형 현재 사용자 로그인 시작.
- **대화** — 스트리밍 응답, 취소, 최근 대화 기록, Markdown. SQLite 저장은 Desktop이 담당합니다.
- **모델 프로필** — 이름 붙은 OpenAI 호환 프로필과 제한된 대체 라우팅. API 키는 Windows 자격 증명 관리자에 보관되며 요청은 사용자가 지정한 엔드포인트로만 전송됩니다.
- **통제된 Windows 도구** — Desktop에서 정책·승인·제한 실행·감사: 시스템 진단, 등록된 앱, 창, 범위 제한 파일·클립보드, 명시적 메모리, 알림, 에이전트 작업. 임의 셸 실행과 영구 삭제는 일반 도구로 노출하지 않습니다.
- **MCP** — Streamable HTTP와 번들 stdio 샘플, 정확한 이름 기반 도구 허용 목록과 호출별 Desktop 승인.
- **컨텍스트·음성** — 사용자 주도 화면 컨텍스트, 제한된 브라우저/UI Automation, 선택형 음성 기능(한계는 감사 문서 참고).

## 구조

```mermaid
flowchart LR
  subgraph Desktop["LIGClaw.Desktop (WPF)"]
    UI[UI / 트레이] --> APP[Application<br/>유스케이스 + 포트]
    APP --> DOM[Domain 정책]
    APP --> WIN[Windows 어댑터<br/>도구 · SQLite · 자격 증명]
  end
  APP <-- "Named Pipe JSON-RPC<br/>(contracts/, 페이로드 4 MiB 제한)" --> SC["사이드카 (Node.js)<br/>에이전트 런타임 + MCP"]
  SC --> LLM[(사용자 지정 모델 엔드포인트)]
  SC --> MCP[(MCP 서버)]
```

외부 효과와 영속성에 대한 최종 권한은 Desktop에 있고, 사이드카는 교체 가능한 에이전트 런타임만 담당합니다. 계약 버전/해시가 다르면 거부됩니다.

```text
src/LIGClaw.Desktop       WPF 구성, 오케스트레이션, 수명 주기
src/LIGClaw.Application   유스케이스와 포트
src/LIGClaw.Domain        도메인 정책
src/LIGClaw.Contracts     생성된 RPC 계약과 프레이밍
sidecar                   에이전트 런타임과 MCP 어댑터
contracts                 스키마 우선 RPC·도구 정의
tests                     결정적 계약·정책·어댑터 테스트
```

## 빠른 시작

```powershell
./scripts/verify.ps1   # 타입 검사, 테스트, 의존성 감사, .NET 포맷·빌드·테스트
./scripts/run.ps1      # 사이드카를 빌드하고 Desktop 실행
```

창을 닫아도 트레이에 남으며 트레이 메뉴에서 종료합니다. LIGClaw가 실행 중이 아닐 때 `./scripts/smoke-sidecar.ps1`로 실제 프로세스 핸드셰이크, 하트비트, 강제 종료 후 재시작, 정리를 점검할 수 있습니다.

`contracts/`를 바꾼 뒤에는 `npm run generate --prefix sidecar`를 실행하고 생성 결과를 함께 커밋하십시오.

## 요구 환경

- Windows 10(최소 목표 1809, 빌드 17763) 또는 Windows 11
- .NET SDK 10.0.103 이상(같은 기능 밴드의 후속 패치, `global.json`)
- Node.js 24
- PowerShell 7 또는 Windows PowerShell 5.1

대화 데이터: `%LOCALAPPDATA%\LIGClaw\Data\ligclaw.db`. API 키는 Windows 자격 증명 관리자에 별도 보관됩니다.

## 문서

[인수인계](docs/HANDOFF.md) · [구현 계획](docs/IMPLEMENTATION_PLAN.md) · [디자인 시스템](docs/DESIGN_SYSTEM.md) · [아키텍처 결정](docs/adr/) · [릴리스 강화 계획](docs/C_STAGE_PLAN.md). 사용하지 않는 Dify 공급자는 재현 가능한 로컬 패키지로 모델 SDK에서 제거했습니다([의존성 결정](docs/adr/0037-remove-unused-dify-provider.md), [벤더 출처](sidecar/vendor/README.md)).

## 라이선스

저장소에 라이선스 파일이 없어 기본적으로 모든 권리가 소유자에게 있습니다. 벤더링된 서드파티 패키지는 각자의 라이선스를 따릅니다(`sidecar/vendor/README.md`).
