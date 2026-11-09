# Kenneyデザイン確認シーン

採用したKenney Space Shooter Remasteredの静止画素材を使う確認用シーンです。
`Assets/Scenes/EnemyArtComparison_Kenney.unity`を開いて再生します。
既存の本番シーンへの反映は行っていません。

## 操作

- WASD／矢印キー：自機を移動
- Z長押し：左方向に連射
- Shift長押し：スロー。離すとゲージが回復

自機は右側から左へ射撃します。敵は上から通常型・Tank・Speed・Snakeです。
撃破または画面外消滅の後、同じレーンに同じ種類の敵が再登場します。
Tank・Speed・Snakeは射撃しません。
自機の被弾・ゲームオーバーは、この確認用シーンでは扱いません。

## 残している素材

`Assets/kenney_space-shooter-remastered`には、現在参照している6枚のPNGとライセンス文書だけを収録しています。

| 用途 | ファイル名 |
| --- | --- |
| 自機 | playerShip1_blue.png |
| 通常型 | enemyRed1.png |
| Tank | enemyRed4.png |
| Speed | enemyRed2.png |
| Snake | enemyRed5.png |
| 自機弾 | laserBlue07.png |

色違い、別形状、背景、音、プレビュー、編集用元データなどの未使用ファイルは含めていません。
付属の[ライセンス文書](../kenney_space-shooter-remastered/license.txt)は保持しています。
配布元：[Kenney Space Shooter Remastered](https://kenney.nl/assets/space-shooter-remastered)（CC0）。

## 表示・実装

- 自機・敵・自機弾は静止画を使用し、コマアニメーションはありません。
- 敵はHPが0になると消えます。噴射、被弾点滅、撃破エフェクト、シールドは追加していません。
- スローゲージはUnity UIで組んだ連続バーです。残量表示、消費、回復に対応しています。
- 発光、低残量警告、効果音、画面の色変化などの追加演出はありません。

`PlayerAttack`、`PlayerBullet`、`EnemyHealth`、`SlowMode`の既存処理を使用しています。
このフォルダの2つのスクリプトは、確認用の自機移動と敵の再登場を担当します。

## 確認

整理前のKenneyシーンでは、Unity 6000.3.9f1のPlayモードで移動・射撃・物理衝突によるダメージ・撃破・再登場、スロー解除とエネルギー回復を確認済みです。

整理後にもUnityでコンパイルし、シーンと6つのプレハブを読み込んでスクリプト・画像の参照切れがないことを確認しました。Kenneyの画像参照は6枚、Animatorは0件です。
