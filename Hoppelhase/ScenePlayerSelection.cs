using System;
using System.Drawing;

using MonoTouch.Foundation;
using MonoTouch.SpriteKit;
using MonoTouch.UIKit;
using System.Threading;

namespace Hoppelhase
{
    public class ScenePlayerSelection : SKScene
    {
        enum GameStates
        {
            WUERFELN,
            ZIEHEN,
            GEWONNEN
        }

        int wuerfelAbstandVomRand = 3;
        bool playerSelection = true;
        int numberPlayer = 1;
        int currentPlayer = 1;
        int lastPoints = 1;
        GameStates gameState = GameStates.WUERFELN;

        int[] currentFieldOfPlayer = new int[]{ -1, -1, -1, -1 };
        SKSpriteNode bg_start;
        SKSpriteNode bg_game;
        SKSpriteNode playerNumberArrow;
        SKSpriteNode losArrow;
        SKSpriteNode wuerfel;
        SKSpriteNode restart;
        SKSpriteNode[] player;

        RectangleF restartField;

        RectangleF[] playerSelectionFields = new RectangleF[4]
        {
            new RectangleF(202, 413, 80, 65),
            new RectangleF(368, 426, 80, 61),
            new RectangleF(506, 428, 78, 62),
            new RectangleF(609, 441, 76, 53)
        };
        RectangleF losSelectionField = new RectangleF(892, 714, 1024 - 892, 768 - 714);

        //int startFieldsRadius = 20;
        RectangleF[] startFields = new RectangleF[]
        { 
            new RectangleF(850 - 30, 145 - 30, 60, 60),
            new RectangleF(970 - 30, 145 - 30, 60, 60), 
            new RectangleF(850 - 30, 40 - 30, 60, 60), 
            new RectangleF(970 - 30, 40 - 30, 60, 60) 
        };

        RectangleF[] wuerfelFields = new RectangleF[4];

        Point[] gameFields = new Point[]
        {
            new Point(691, 157),
            new Point(582, 202),
            new Point(468, 230),
            new Point(370, 200),
            new Point(303, 121),
            new Point(184, 128),
            new Point(189, 232),
            new Point(257, 309),
            new Point(360, 359),
            new Point(467, 390),
            new Point(577, 395),
            new Point(687, 405),
            new Point(785, 427),
            new Point(854, 508),
            new Point(850, 605),
            new Point(778, 653),
            new Point(686, 631),
            new Point(595, 590),
            new Point(507, 648),
            new Point(393, 694),
            new Point(284, 721),
            new Point(178, 697),
            new Point(127, 612),
            new Point(169, 500)
        };

        public ScenePlayerSelection(SizeF size) : base(size)
        {
            setBackground();

            // init wuerfelFields
            var w = SKSpriteNode.FromImageNamed("Wuerfel_1.png");
            var wWidth = w.Size.Width;
            var wHeight = w.Size.Height;

            wuerfelFields[0] = new RectangleF((this.Size.Width / 2) - wWidth / 2, wuerfelAbstandVomRand, wWidth, wHeight);
            wuerfelFields[1] = new RectangleF((this.Size.Width / 2) - wWidth / 2, (this.Size.Height) - wHeight - wuerfelAbstandVomRand, wWidth, wHeight);
            wuerfelFields[2] = new RectangleF(wuerfelAbstandVomRand, this.Size.Height / 2 - wHeight / 2, wWidth, wHeight);
            wuerfelFields[3] = new RectangleF(this.Size.Width - wuerfelAbstandVomRand - wWidth, this.Size.Height / 2 - wHeight / 2, wWidth, wHeight);

            restart = SKSpriteNode.FromImageNamed("Restart.png");
            restartField = new RectangleF(this.Size.Width - restart.Size.Width, this.Size.Height - restart.Size.Height, restart.Size.Width, restart.Size.Height);
            restart.Position = new PointF(restartField.Location.X + restart.Size.Width / 2, restartField.Location.Y + restart.Size.Height / 2);
        }

        void setBackground()
        {
            if (playerSelection)
            {
                #if !DEBUG
                this.RunAction(SKAction.PlaySoundFileNamed("Hasenhuepfer.m4a", true));
                #endif

                RemoveAllChildren();

                if (bg_start == null)
                {
                    bg_start = SKSpriteNode.FromImageNamed("Hoppelhase_Startbild.png");
                    bg_start.Position = new PointF(this.Size.Width / 2, this.Size.Height / 2);
                }
                AddChild(bg_start);

                if (playerNumberArrow == null)
                {
                    playerNumberArrow = SKSpriteNode.FromImageNamed("Pfeil_blau");
                    playerNumberArrow.Size = new SizeF(playerNumberArrow.Size.Width / 2, playerNumberArrow.Size.Height / 2);
                }
                setPlayerNumberArrowPosition();
                AddChild(playerNumberArrow);

                if (losArrow == null)
                {
                    losArrow = SKSpriteNode.FromImageNamed("Pfeil_rot");
                    losArrow.Size = new SizeF(losArrow.Size.Width / 2, losArrow.Size.Height / 2);
                }
                losArrow.Position = getLosArrowPosition();
                AddChild(losArrow);

                animatePlayerNumberArrow();
            }
            else
            {
                RemoveAllChildren();

                if (bg_game == null)
                {
                    bg_game = SKSpriteNode.FromImageNamed("Hoppelhase_Spielfeld.png");
                    bg_game.Position = new PointF(this.Size.Width / 2, this.Size.Height / 2);
                }
                AddChild(bg_game);

                AddChild(restart);

            }
        }

        public override void TouchesBegan(NSSet touches, UIEvent evt)
        {
            // Called when a touch begins
            foreach (var touch in touches)
            {
                var location = ((UITouch)touch).LocationInNode(this);
                Console.WriteLine("Touched: x: " + location.X + ", y: " + location.Y);
                if (playerSelection)
                {
                    handleTouchInPlayerSelection(location);
                }
                else
                {
                    handleTouchInGame(location);
                }
            }
        }

        void handleTouchInPlayerSelection(PointF location)
        {
            if (losSelectionField.Contains(location))
            {
                playerSelection = false;
                setBackground();
                initGame();
            }
            else
            {
                for (var i = 0; i < 4; i++)
                {
                    RectangleF rect = playerSelectionFields[i];
                    if (rect.Contains(location))
                    {
                        numberPlayer = i + 1;
                        setPlayerNumberArrowPosition();
                        animatePlayerNumberArrow();
                        animateLosArrow();
                        break;
                    }
                }
            }
        }

        void handleTouchInGame(PointF location)
        {
            RectangleF rect = wuerfelFields[currentPlayer - 1];
            if (gameState == GameStates.WUERFELN && rect.Contains(location))
            {
                gameState = GameStates.ZIEHEN;
                animateWuerfel();
            }
            else
            {
                if (restartField.Contains(location))
                {
                    playerSelection = true;
                    setBackground();
                }
            }
        }

        void initGame()
        {
            currentFieldOfPlayer = new int[]{ -1, -1, -1, -1 };
            currentPlayer = 1;
            lastPoints = 1;
            gameState = GameStates.WUERFELN;

            // Spielfiguren
            if (player != null)
            {
                Console.WriteLine("Removing all player sprites");
                RemoveChildren(player);
            }
            player = new SKSpriteNode[numberPlayer];
            for (var i = 0; i < numberPlayer; i++)
            {
                player[i] = new SKSpriteNode(string.Format("Hase_{0:d}.png", i + 1));
                var startFieldLoc = startFields[i].Location;
                var startFieldWidth = startFields[i].Width;
                var startFieldHeight = startFields[i].Height;
                player[i].Position = new PointF(startFieldLoc.X + startFieldWidth / 2, startFieldLoc.Y + startFieldHeight / 2);
                AddChild(player[i]);
            }

            // Würfel
            string wuerfelImageName = string.Format("Wuerfel_{0:d}.png", lastPoints);
            if (wuerfel != null)
            {
                RemoveChildren(new SKNode[] { wuerfel });
            }
            wuerfel = SKSpriteNode.FromImageNamed(wuerfelImageName);
            var wuerfelFieldLocation = wuerfelFields[currentPlayer - 1].Location;
            wuerfel.Position = new PointF(wuerfelFieldLocation.X + wuerfel.Size.Width / 2, wuerfelFieldLocation.Y + wuerfel.Size.Height / 2);
            AddChild(wuerfel);
        }



        void moveWuerfelForCurrentPlayer()
        {
            var wuerfelFieldLocation = wuerfelFields[currentPlayer - 1].Location;
            wuerfel.RunAction(SKAction.MoveTo(new PointF(wuerfelFieldLocation.X + wuerfel.Size.Width / 2, wuerfelFieldLocation.Y + wuerfel.Size.Height / 2), 0.5), () => {
                gameState = GameStates.WUERFELN;
            });
        }

        void setPlayerNumberArrowPosition()
        {
            playerNumberArrow.Position = new PointF(playerSelectionFields[numberPlayer - 1].Location.X + (playerSelectionFields[numberPlayer - 1].Size.Width / 2),
                playerSelectionFields[numberPlayer - 1].Location.Y - playerSelectionFields[numberPlayer - 1].Size.Height - 3);
        }

        void animateLosArrow()
        {
            var origPosY = getLosArrowPosition().Y;
            var losArrowAction1 = SKAction.MoveToY(origPosY + losSelectionField.Size.Height / 2, 0.3);
            var losArrowAction2 = SKAction.MoveToY(origPosY, 0.2);
            losArrow.RunAction(SKAction.Sequence(new [] { losArrowAction1, losArrowAction2, losArrowAction1, losArrowAction2 }));
        }

        void animatePlayerNumberArrow()
        {
            var action1 = SKAction.RotateByAngle((float)Math.PI / 8, 0.5);
            var action2 = SKAction.RotateByAngle((float)Math.PI / 4 * -1, 0.5);
            var action3 = SKAction.RotateByAngle((float)Math.PI / 8, 0.5);
            playerNumberArrow.RunAction(SKAction.Sequence(new[]
            {
                action1,
                action2,
                action3
            }));
        }

        void animatePlayerStuck(int playerIndex)
        {
            var action1 = SKAction.RotateByAngle((float)Math.PI / 8, 0.3);
            var action2 = SKAction.RotateByAngle((float)Math.PI / 4 * -1, 0.3);
            var action3 = SKAction.RotateByAngle((float)Math.PI / 8, 0.3);
            player[playerIndex].RunAction(SKAction.Sequence(new[]
            {
                action1,
                action2,
                action3
            }));
        }

        void animateWuerfel()
        {
            var playerIndex = currentPlayer - 1;

            var r = new Random();

            int numberOfRandomTextures = 10;
            var wuerfelTextures = new SKTexture[numberOfRandomTextures];

            int wValue = 1;
            for (int i = 0; i < numberOfRandomTextures; i++)
            {
                wValue = r.Next(6) + 1;
                wuerfelTextures[i] = SKTexture.FromImageNamed(string.Format("Wuerfel_{0:d}.png", wValue));
            }
            lastPoints = wValue;
            Console.WriteLine("{0:d} gewürfelt", lastPoints);

            var action1 = SKAction.PlaySoundFileNamed("wuerfeln_1.m4a", false);
            var action2 = SKAction.AnimateWithTextures(wuerfelTextures, 0.5 / numberOfRandomTextures);
            wuerfel.RunAction(SKAction.Sequence(new[] { action1, action2 }), () =>
            {
                Console.WriteLine("Würfel Animation beendet");

                if (currentFieldOfPlayer[playerIndex] + lastPoints < gameFields.Length)
                {
                    Console.WriteLine("Springe {0:d}", lastPoints);
                    SKAction[] moveActions = new SKAction[lastPoints];
                    for (int i = 0; i < lastPoints; i++)
                    {
                        moveActions[i] = SKAction.MoveTo(gameFields[currentFieldOfPlayer[playerIndex] + i + 1], 0.3);
                    }
                    player[playerIndex].RunAction(SKAction.Sequence(moveActions), () =>
                    {
                        currentFieldOfPlayer[playerIndex] = currentFieldOfPlayer[playerIndex] + lastPoints;
                        if (currentFieldOfPlayer[playerIndex] == (gameFields.Length - 1))
                        {
                            // G E W O N N E N
                            gameState = GameStates.GEWONNEN;

                            var winSign = SKSpriteNode.FromImageNamed("Gewonnen.png");
                            winSign.Position = new PointF(this.Size.Width / 2, this.Size.Height / 2);
                            winSign.ZPosition = 1;
                            AddChild(winSign);

                            var playerSprite = player[playerIndex];
                            playerSprite.ZPosition = 2;
                            playerSprite.RunAction(SKAction.MoveTo(new PointF(100, this.Size.Height / 2), 0.2), () => {
                                var soundAction = SKAction.PlaySoundFileNamed("Clapping Crowd Studio 03.m4a", false);
                                var origPosY = player[playerIndex].Position.Y;
                                var jumpAction1 = SKAction.MoveToY(origPosY + playerSprite.Size.Height / 2, 0.2);
                                var jumpAction2 = SKAction.MoveToY(origPosY, 0.2);
                                player[playerIndex].RunAction(SKAction.Sequence(new [] { soundAction, jumpAction1, jumpAction2, jumpAction1, jumpAction2, jumpAction1, jumpAction2, jumpAction1, jumpAction2 }));
                            });
                        }
                        else
                        {
                            advancePlayer();
                        }
                    });
                    //var path = new MonoTouch.CoreGraphics.CGPath();
                    //path.AddCurveToPoint()
                    // SKAction.FollowPath(path, 1)
                    // player[playerIndex].RunAction(SKAction.MoveTo(gameFields[currentFieldOfPlayer[playerIndex]], lastPoints * 0.3));
                }
                else
                {
                    animatePlayerStuck(playerIndex);
                    advancePlayer();
                }
            });


        }

        void advancePlayer()
        {
            currentPlayer++;
            if (currentPlayer > numberPlayer)
            {
                currentPlayer = 1;
            }
            moveWuerfelForCurrentPlayer();
        }

        PointF getLosArrowPosition()
        {
            return new PointF(losSelectionField.Location.X + losSelectionField.Width / 2, losSelectionField.Y - losSelectionField.Size.Height - 3);
        }



        public override void Update(double currentTime)
        {
            // Run before each frame is rendered
            base.Update(currentTime);
        }
    }
}
