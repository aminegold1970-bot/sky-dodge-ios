import SpriteKit
import UIKit

final class GameScene: SKScene {
    private enum State { case ready, playing, over }

    private var state: State = .ready
    private let player = SKShapeNode(circleOfRadius: 20)
    private let halo = SKShapeNode(circleOfRadius: 34)
    private var hazards: [SKShapeNode] = []
    private var gems: [SKShapeNode] = []

    private let scoreLabel = SKLabelNode(fontNamed: "AvenirNext-Bold")
    private let livesLabel = SKLabelNode(fontNamed: "AvenirNext-Bold")
    private let centerLabel = SKLabelNode(fontNamed: "AvenirNext-Bold")

    private var score = 0
    private var lives = 3
    private var best = 0
    private var fallSpeed: CGFloat = 220
    private var spawnTimer: TimeInterval = 0
    private var scoreTimer: TimeInterval = 0
    private var lastTime: TimeInterval = 0

    private let impact = UIImpactFeedbackGenerator(style: .medium)

    override func didMove(to view: SKView) {
        backgroundColor = UIColor(red: 0.03, green: 0.05, blue: 0.16, alpha: 1)
        scaleMode = .resizeFill
        best = UserDefaults.standard.integer(forKey: "skydodge.best")

        for _ in 0..<28 {
            let star = SKShapeNode(circleOfRadius: CGFloat.random(in: 0.8...2.6))
            star.fillColor = UIColor.white.withAlphaComponent(CGFloat.random(in: 0.15...0.5))
            star.strokeColor = .clear
            star.position = CGPoint(
                x: CGFloat.random(in: 0...size.width),
                y: CGFloat.random(in: 0...size.height)
            )
            star.zPosition = -5
            addChild(star)
        }

        halo.fillColor = UIColor(red: 0.35, green: 0.93, blue: 1, alpha: 0.16)
        halo.strokeColor = .clear
        halo.zPosition = -1
        player.addChild(halo)

        player.fillColor = UIColor(red: 0.35, green: 0.93, blue: 1, alpha: 1)
        player.strokeColor = .clear
        player.zPosition = 5
        player.position = CGPoint(x: size.width / 2, y: 90)
        addChild(player)

        scoreLabel.fontSize = 22
        scoreLabel.fontColor = .white
        scoreLabel.horizontalAlignmentMode = .left
        scoreLabel.position = CGPoint(x: 18, y: size.height - 42)
        scoreLabel.zPosition = 10
        addChild(scoreLabel)

        livesLabel.fontSize = 22
        livesLabel.fontColor = UIColor(red: 1, green: 0.72, blue: 0.78, alpha: 1)
        livesLabel.horizontalAlignmentMode = .right
        livesLabel.position = CGPoint(x: size.width - 18, y: size.height - 42)
        livesLabel.zPosition = 10
        addChild(livesLabel)

        centerLabel.fontSize = 20
        centerLabel.fontColor = .white
        centerLabel.horizontalAlignmentMode = .center
        centerLabel.numberOfLines = 0
        centerLabel.lineBreakMode = .byWordWrapping
        centerLabel.preferredMaxLayoutWidth = max(200, size.width - 48)
        centerLabel.position = CGPoint(x: size.width / 2, y: size.height / 2)
        centerLabel.zPosition = 10
        addChild(centerLabel)

        reset()
        state = .ready
        updateLabels()
    }

    override func update(_ currentTime: TimeInterval) {
        if lastTime == 0 {
            lastTime = currentTime
            return
        }
        let dt = min(currentTime - lastTime, 0.05)
        lastTime = currentTime

        switch state {
        case .ready:
            player.position.x = size.width / 2 + sin(currentTime * 2) * 12
            return
        case .over:
            return
        case .playing:
            break
        }

        scoreTimer += dt
        if scoreTimer >= 1 {
            scoreTimer -= 1
            score += 1
            updateLabels()
        }

        fallSpeed = 220 + min(CGFloat(score) * 3, 300)
        spawnTimer -= dt
        if spawnTimer <= 0 {
            spawnTimer = max(0.42, 1.05 - Double(score) * 0.0055) * Double.random(in: 0.8...1.2)
            if Double.random(in: 0...1) < 0.24 {
                spawnGem()
            } else {
                spawnHazard()
            }
        }

        move(&hazards, dt, dangerous: true)
        guard state == .playing else { return }
        move(&gems, dt, dangerous: false)
    }

    override func touchesBegan(_ touches: Set<UITouch>, with event: UIEvent?) {
        handle(touches)
    }

    override func touchesMoved(_ touches: Set<UITouch>, with event: UIEvent?) {
        handle(touches)
    }

    private func handle(_ touches: Set<UITouch>) {
        guard let touch = touches.first else { return }
        if state != .playing {
            start()
            return
        }
        let point = touch.location(in: self)
        player.position.x = max(24, min(size.width - 24, point.x))
    }

    private func spawnHazard() {
        let node = SKShapeNode(circleOfRadius: CGFloat.random(in: 12...24))
        node.fillColor = UIColor(red: 1, green: CGFloat.random(in: 0.28...0.55), blue: 0.24, alpha: 1)
        node.strokeColor = .clear
        node.position = CGPoint(x: CGFloat.random(in: 30...max(31, size.width - 30)), y: size.height + 40)
        node.zPosition = 3
        addChild(node)
        hazards.append(node)
    }

    private func spawnGem() {
        let path = CGMutablePath()
        path.move(to: CGPoint(x: 0, y: 17))
        path.addLine(to: CGPoint(x: 15, y: 0))
        path.addLine(to: CGPoint(x: 0, y: -17))
        path.addLine(to: CGPoint(x: -15, y: 0))
        path.closeSubpath()
        let node = SKShapeNode(path: path)
        node.fillColor = UIColor(red: 1, green: 0.85, blue: 0.25, alpha: 1)
        node.strokeColor = .clear
        node.position = CGPoint(x: CGFloat.random(in: 30...max(31, size.width - 30)), y: size.height + 40)
        node.zPosition = 4
        addChild(node)
        gems.append(node)
    }

    private func move(_ list: inout [SKShapeNode], _ dt: TimeInterval, dangerous: Bool) {
        for index in stride(from: list.count - 1, through: 0, by: -1) {
            let node = list[index]
            node.position.y -= fallSpeed * CGFloat(dt)

            let radius = dangerous ? node.frame.width / 2 + 14 : 28
            if hypot(node.position.x - player.position.x, node.position.y - player.position.y) < radius {
                node.removeFromParent()
                list.remove(at: index)
                if dangerous {
                    hit()
                    guard state == .playing else { return }
                } else {
                    score += 10
                    updateLabels()
                    impact.impactOccurred()
                }
                continue
            }

            if node.position.y < -50 {
                node.removeFromParent()
                list.remove(at: index)
            }
        }
    }

    private func hit() {
        lives -= 1
        impact.impactOccurred()
        updateLabels()
        if lives <= 0 {
            end()
        }
    }

    private func reset() {
        hazards.forEach { $0.removeFromParent() }
        gems.forEach { $0.removeFromParent() }
        hazards.removeAll()
        gems.removeAll()
        score = 0
        lives = 3
        fallSpeed = 220
        spawnTimer = 0.6
        scoreTimer = 0
        player.position = CGPoint(x: size.width / 2, y: 90)
        updateLabels()
    }

    private func start() {
        reset()
        state = .playing
        updateLabels()
        impact.impactOccurred()
    }

    private func end() {
        state = .over
        if score > best {
            best = score
            UserDefaults.standard.set(best, forKey: "skydodge.best")
        }
        updateLabels()
    }

    private func updateLabels() {
        scoreLabel.text = "SCORE  \(score)"
        livesLabel.text = String(repeating: "♥", count: max(0, lives))
        switch state {
        case .ready:
            centerLabel.isHidden = false
            centerLabel.text = "SKY DODGE\n\nDrag to move\nDodge red meteors\nCollect gold gems\n\nTAP TO PLAY"
        case .over:
            centerLabel.isHidden = false
            centerLabel.text = "GAME OVER\n\nSCORE  \(score)\nBEST  \(best)\n\nTAP TO RESTART"
        case .playing:
            centerLabel.isHidden = true
        }
    }
}
