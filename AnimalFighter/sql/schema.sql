-- W10_Student 제공 00_setup.sql에서 새 DB와 테이블을 만드는 부분만 가져왔다.
-- 기말용 DB 이름으로 분리하고 기존 데이터와 계정은 보존한다.
CREATE DATABASE IF NOT EXISTS animal_fighter CHARACTER SET utf8mb4;
USE animal_fighter;


-- ── 1. 플레이어 ─────────────────────────────────────────────
--   best_score · total_score · games_played 는 랭킹 화면용으로 일부러 저장합니다.
--   판 결과를 저장할 때 같은 트랜잭션에서 함께 고칩니다.
CREATE TABLE IF NOT EXISTS players (
    id             INT          AUTO_INCREMENT PRIMARY KEY,
    nickname       VARCHAR(20)  NOT NULL UNIQUE,
    best_score     INT          NOT NULL DEFAULT 0,
    total_score    BIGINT       NOT NULL DEFAULT 0,
    games_played   INT          NOT NULL DEFAULT 0,
    created_at     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    last_login_at  DATETIME     NULL,
    INDEX idx_best_score (best_score),
    -- ★ 9주차 추가 : 랭킹 쿼리 ORDER BY best_score DESC, id 전용 인덱스
    --   idx_best_score 만 있으면 정렬 방향이 섞여서(DESC · ASC) 인덱스를 못 쓰고
    --   전체를 읽어 정렬합니다 (EXPLAIN → type ALL · Using filesort).
    INDEX idx_rank (best_score DESC, id)
);


-- ── 2. 판 ───────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS matches (
    id          BIGINT    AUTO_INCREMENT PRIMARY KEY,
    started_at  DATETIME  NOT NULL,
    ended_at    DATETIME  NULL
);


-- ── 3. 판 결과 (players ↔ matches 의 N:M 연결) ──────────────
CREATE TABLE IF NOT EXISTS match_results (
    match_id   BIGINT  NOT NULL,
    player_id  INT     NOT NULL,
    score      INT     NOT NULL,
    ranking    INT     NOT NULL,
    coins      INT     NOT NULL DEFAULT 0,
    gems       INT     NOT NULL DEFAULT 0,
    PRIMARY KEY (match_id, player_id),
    FOREIGN KEY (match_id)  REFERENCES matches(id),
    FOREIGN KEY (player_id) REFERENCES players(id)
);
