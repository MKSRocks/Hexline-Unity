using UnityEngine;

namespace MKS.Hexline
{
    [AddComponentMenu("MKS/Hexline")]
    public sealed class HexlineGame : MonoBehaviour
    {
        private RelayBoard board = new RelayBoard();
        private int hint = -1;
        private GUIStyle label;
        private static readonly Color Ink = new Color32(11,18,35,255);
        private static readonly Color Mint = new Color32(86,243,195,255);
        private static readonly Color Coral = new Color32(247,96,109,255);

        private void Tile(Rect rect, Color color, string text, int size)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            label.fontSize = size;
            label.normal.textColor = color.grayscale > .49f ? Ink : Color.white;
            GUI.Label(rect, text, label);
        }

        private void OnGUI()
        {
            if (label == null) label = new GUIStyle(GUI.skin.label)
                { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            var matrix = GUI.matrix;
            var tint = GUI.color;
            float s = Mathf.Min(Screen.width / 900f, Screen.height / 640f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-900*s)/2,(Screen.height-640*s)/2,0),
                Quaternion.identity, new Vector3(s,s,1));
            Tile(new Rect(0,0,900,640), Ink, "", 12);
            Tile(new Rect(30,20,280,50), Ink, "H E X L I N E", 32);
            Tile(new Rect(530,20,340,50), Ink, "MOVES  " + (RelayBoard.Budget-board.Turn)
                + "     /     RELAYS  " + ((board.Keys&1)+(board.Keys>>1)) + " of 2", 18);
            string status = board.Won ? "EXTRACTION COMPLETE" : board.Lost ? "OUT OF TIME" :
                hint == -2 ? "No route left. Restart to try again." : "Visit both relays and exit. Select your ship to wait.";
            Tile(new Rect(52,85,796,42), Mint, status, 18);
            for (int i=0;i<RelayBoard.Count;i++)
            {
                int row=i/7;
                var rect = new Rect(52+(i%7)*89+row*44.5f,151+row*67,84,61);
                bool legal=board.Legal(i);
                bool danger=RelayBoard.Hot(i,board.Turn+1);
                char t=RelayBoard.Tiles[i];
                bool claimed=(i==6 && (board.Keys&1)!=0)||(i==28 && (board.Keys&2)!=0);
                Color color = i==hint ? Color.yellow : i==board.Cell ? Mint : danger ? Coral :
                    t=='#' ? new Color32(21,30,48,255) : legal ? new Color32(44,109,153,255) :
                    new Color32(41,54,82,255);
                string text = i==board.Cell ? (i==hint ? "WAIT" : danger ? "MOVE!" : "SHIP") :
                    danger ? "X" : claimed ? "ON" : t=='R' ? "RELAY" : t=='E' ? "EXIT" :
                    t=='#' ? "//" : t=='A'||t=='B' ? "SAFE" : legal ? "+" : "";
                Tile(rect,color,text,15);
                if (GUI.Button(rect,"",GUIStyle.none) && legal && board.Move(i)) hint=-1;
            }
            Tile(new Rect(50,494,800,38),Ink,"BLUE  available     /     X  fires next turn     /     SAFE  alternates     /     //  wall",16);
            if (GUI.Button(new Rect(225,552,210,52),"SHOW NEXT MOVE"))
            {
                hint=board.Hint();
                if(hint<0) hint=-2;
            }
            if (GUI.Button(new Rect(465,552,210,52),"RESTART"))
            {
                board=new RelayBoard();
                hint=-1;
            }
            GUI.matrix=matrix;
            GUI.color=tint;
        }
    }
}
