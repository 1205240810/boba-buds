using System;

namespace Boba;

public sealed partial class Scene
{
    void LocalEvent(Shift s, bool plan)
    {
        var h = s.Map.Half;
        var d = s.Map.Depth;
        int day = s.Script;
        switch (day)
        {
            case 1:
                Add("letterbox", h + 1.432f, -1.424f, -.414f, 1.267f, .283f);
                Add("pegboard", -h - 1.823f, -.771f, -.412f, 1.121f, .457f);
                break;
            case 2:
                for (int j = -1; j <= 1; j += 2)
                {
                    Add("picnic", j * (h + 2.179f), -1.667f, -.402f, .969f, j * .293f);
                    Doll(j < 0 ? 4 : 1, j * (h + 1.552f), -.527f, -.402f, .917f, -j * .711f, false, 0, default, 0, true);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = (i * .31f + .312f * t) % 1;
                        Add("heart", (h + 1.47f + .48f * M.Cos(a * 5)) * j, -.819f, .834f + 1.79f * a, .26f * (1 - a));
                    }
                }
                break;
            case 3:
                Add("tin", h + .953f, 2.482f, -.019f, 1.181f, 0, -1.43f);
                Add("tin", h + 1.721f, 2.511f, -.428f, 1.324f);
                for (int j = 0; j < 14; j++)
                    Add("bubble", h + .922f + .865f * M.Sin(j * 3.825f), 1.477f - .135f * j, -.291f, .141f);
                break;
            case 4:
                Add("pegboard", -h - 1.847f, -.67f, -.429f, 1.183f, .323f);
                break;
            case 5:
                Add("supply", h + 1.824f, -2.933f, -.311f, 1.238f);
                for (int i = 0; i < 7; i++)
                    Add("icing", h + 1.791f + .305f * M.Sin(i), -2.903f + .274f * M.Cos(i * 2), .696f + .171f * (i % 2), 1.745f, i);
                break;
            case 7:
            case 15:
                if (s.Broken && !plan)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        float a = (.687f * t + i * .131f) % 1;
                        Add("puff", .224f * M.Sin(5.2f * a), -d - .861f, 1.546f + a * 1.636f,
                            .237f * (1 - a * a), 0, 0, 0, 0x687080);
                    }
                }
                break;
            case 8:
                float x = h + 2.345f;
                Add("dj", x, -1.504f, -.315f, .827f, -1.166f);
                Doll(2, x + .631f, -1.221f, -.317f, 1.033f, -1.211f, false, 0, default, 0, true, 0, s.Music ? 1 : 0);
                for (int j = -1; j <= 1; j += 2)
                {
                    Add("speaker", x, -1.467f + 2.228f * j, -.313f, 1.077f + (s.Music ? .041f * M.Sin(t * 13) : 0), -.582f);
                    Add("record", x + .248f * j, -1.519f - .643f * j, .671f, .758f, t * 3);
                }
                for (int j = 0; j < 11; j++)
                {
                    float a = (.422f * t + j * .181f) % 1;
                    Add("note", x - 1.478f * M.Sin(j * 5), .411f + 2.379f * M.Cos(j * .593f), .698f + 3.311f * a,
                        (s.Music ? .961f : .624f) * (1 - a * .771f), 0, 0, M.Sin(j + t * 3) * .277f);
                }
                break;
            case 10:
                for (int k = 0; k < 4; k++)
                {
                    float u = (t * 1.151f + 1.106f * k) % 19.6f;
                    Doll(k, -14.6f + u, -d - 4.43f, -.205f, .731f, 1.571f, false, M.Sin(t * 8.3f + k), default, 0, false, 0, 0, 0, 0, false, k, 2);
                }
                break;
            case 11:
                for (int j = 0; j < 3; j++)
                    Add("supply", h + 2.337f + j * .716f, -2.226f, -.272f + j * .044f, .93f, -.23f * j);
                break;
            case 12:
                for (int j = -1; j <= 1; j += 2)
                for (int i = 0; i < 3; i++)
                    Add("goldlamp", j * (h + .784f), -1.626f + i * 1.537f, 2.392f, .688f, 0, .123f * M.Sin(t * 1.711f + i));
                break;
            case 13:
            case 14:
            case 16:
                for (int i = 0; i < 31; i++)
                {
                    float a = (t * .34f + .303f * i) % 1;
                    float xx = (i % 2 == 1 ? -1 : 1) * (h + 1.877f * M.Sin(i * 5.124f + t));
                    Add("confetti", xx, 5.663f * M.Sin(i * .789f), 6.07f * (1 - a), .931f, t + i, t * 4, i * .267f, i % 3 == 0 ? 0xE992CB : i % 3 == 1 ? 0xFFE486 : 0x8EDFCE);
                }
                break;
        }
    }
}
