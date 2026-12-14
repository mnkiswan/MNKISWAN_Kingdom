using UnityEngine;
using static Kingdom.Grove;
using static UnityEngine.PrimitiveType;

namespace Kingdom
{
    // Role-specific placeholder rigs. Local +Z is forward.
    internal sealed class Figure
    {
        public readonly Transform Root, Body, Mark;
        readonly Transform[] arms = new Transform[2], legs = new Transform[2], wings = new Transform[2];
        readonly Transform tail;
        public int action;
        public float pulse;
        public Figure(string name, Vector3 pos, int role)
        {
            bool swan = role == 1, king = role == 0, foe = role == 3;
            Root = Node(name, null, pos);
            Body = Node("Rig", Root, Vector3.zero);
            int top = king ? 0xe42e22 : swan ? 0xfff6ec : foe ? 0x532851 : role == 4 ? 0xffa542 : 0x0ea491;
            int skin = foe ? 0x35213b : 0xbb6a43, hair = 0x3f201e, gold = 0xffbf21;
            Shape(Body, Capsule, top, 0, 1, 0, .78f, 1, .56f);
            Shape(Body, Sphere, top, 0, 1.3f, -.1f, .89f, .46f, .77f);
            Shape(Body, Sphere, skin, 0, 1.79f, .06f, 1.05f, 1, .94f);
            Shape(Body, Sphere, swan ? 0xfff9f2 : hair, 0, 1.94f, -.06f, 1.16f, 1.1f, 1.03f);
            if (king)
            {
                Shape(Body, Cube, gold, 0, 1.08f, .288f, .16f, .16f, .055f, 45);
                for (int j = -1; j <= 1; j += 2)
                {
                    Shape(Body, Cylinder, 0xffebc5, .107f * j, 1.22f, .30f, .027f, .26f, .027f, j * 12);
                    for (int k = 0; k < 10; k++)
                    {
                        float a = k * .57f;
                        float radius = .143f - .009f * k;
                        Shape(Body, Sphere, gold, j * (.148f + radius * Mathf.Cos(a)), 2.075f + radius * Mathf.Sin(a), .55f, .081f, .081f, .061f);
                    }
                }
            }
            if (swan)
            {
                Shape(Body, Capsule, hair, 0, 1.53f, -.38f, .91f, 1.58f, .53f);
                Shape(Body, Sphere, 0xff851a, 0, 2.18f, .46f, .55f, .19f, .43f);
                Shape(Body, Cylinder, 0xf04c8a, 0, .65f, 0, 1, .25f, .82f);
                Shape(Body, Cylinder, 0xff96b3, 0, .78f, 0, .89f, .18f, .75f);
                Shape(Body, Cylinder, gold, 0, 2.5f, 0, .53f, .21f, .53f);
                for (int i = -1; i <= 1; i++) Shape(Body, Sphere, gold, i * .21f, 2.66f, 0, .13f, i == 0 ? .47f : .32f, .17f, -i * 19);
            }
            if (king)
            {
                for (int i = -3; i <= 3; i++) Shape(Body, Sphere, hair, i * .138f, 2.29f - Mathf.Abs(i) * .04f, .09f, .33f, .58f, .6f, -24 + i * 12);
                Shape(Body, Cylinder, gold, 0, 2.06f, 0, 1.18f, .12f, 1.05f);
                tail = Node("Curl", Body, new Vector3(0, .76f, -.2f));
                for (int i = 0; i < 19; i++)
                {
                    float a = i * .225f;
                    Shape(tail, Sphere, 0x783b20, .44f * (1 - Mathf.Cos(a)), .38f * (1 - Mathf.Cos(a)) - .32f * Mathf.Sin(a), -.06f * i, .175f, .175f, .2f);
                }
            }
            if (foe) Shape(Body, Cylinder, 0xb44141, 0, 2, 0, 1.25f, .23f, 1.07f);
            for (int i = 0; i < 2; i++)
            {
                int s = i * 2 - 1;
                Shape(Body, Sphere, foe ? 0xffb815 : 0x3f211a, s * .19f, 1.81f, .491f, .135f, foe ? .095f : .21f, .078f, s * 12);
                Shape(Body, Sphere, 0xffffff, s * .19f, 1.86f, .528f, .046f, .056f, .025f);
                if (king || role >= 2)
                {
                    Shape(Body, Sphere, skin, s * .53f, 1.78f, 0, .29f, .37f, .21f);
                    Shape(Body, Sphere, 0xf49067, s * .56f, 1.78f, .084f, .17f, .23f, .09f);

                }
                if (swan)
                {
                    Shape(Body, Sphere, hair, s * .44f, 1.74f, .26f, .18f, .93f, .24f);
                    Shape(Body, Sphere, 0x312431, s * .31f, 2.26f, .32f, .1f, .13f, .09f);
                    wings[i] = Node("Wing", Body, new Vector3(s * .23f, 1.22f, -.32f));
                    for (int j = 0; j < 6; j++)
                        Shape(wings[i], Sphere, j % 2 == 0 ? 0xffffff : 0xffecdf, s * (.38f + j * .16f), -.2f + j * .14f, -j * .05f, .42f, 1 + j * .13f, .21f, -s * (53 - j * 4));
                }
                arms[i] = Node("Arm", Body, new Vector3(.37f * s, 1.26f, 0));
                Shape(arms[i], Capsule, top, .09f * s, -.23f, 0, .27f, .62f, .27f, s * 18);
                Shape(arms[i], Sphere, skin, .16f * s, -.52f, .04f, .26f, .28f, .28f);
                legs[i] = Node("Leg", Body, new Vector3(s * .19f, .71f, 0));
                Shape(legs[i], Capsule, swan ? skin : 0x292136, 0, -.25f, 0, .29f, .65f, .31f);
                Shape(legs[i], Sphere, swan ? 0x308ad5 : top, 0, -.56f, .09f, .36f, .29f, .52f);
                Shape(legs[i], Sphere, 0xfff6ea, 0, -.63f, .12f, .38f, .15f, .56f);
            }
            for (int i = -2; i <= 2; i++)
                Shape(Body, Sphere, 0x692825, i * .043f, 1.602f + i * i * (foe ? -.008f : .008f), .49f, .055f, .036f, .032f);
            if (role == 2)
            {
                Shape(Body, Cylinder, gold, 0, 2, 0, 1.22f, .17f, 1.22f);
                Shape(Body, Sphere, 0x5fffdc, 0, 2.56f, 0, .29f, .41f, .29f);
            }
            if (foe)
            {
                Mark = Node("Marked", Root, new Vector3(0, 3.1f, 0));
                Shape(Mark, Cube, 0xffdd41, 0, 0, 0, .5f, .5f, .5f, 45);
            }
            if (role >= 2) Root.localScale = Vector3.one * (foe ? .85f : .66f);
        }

        public void Pose(float run)
        {
            float time = Time.time, cycle = Mathf.Sin(time * 12) * run;
            pulse = Mathf.Max(0, pulse - Time.deltaTime * 3);
            Body.localPosition = Vector3.up * (wings[0] ? .14f * Mathf.Sin(time * 3) : .085f * Mathf.Abs(cycle) + .02f * Mathf.Sin(time * 4));
            for (int i = 0; i < 2; i++)
            {
                float s = i * 2 - 1;
                legs[i].localRotation = Quaternion.Euler(s * cycle * 42 + (wings[i] ? 28 : 0), 0, 0);
                arms[i].localRotation = Quaternion.Euler(-s * cycle * 38 - pulse * 112, 0, s * (wings[i] ? 35 : 6));
                if (wings[i]) wings[i].localRotation = Quaternion.Euler(0, s * 16, s * 32 * Mathf.Sin(time * 5));
            }
            if (tail) tail.localRotation = Quaternion.Euler(0, Mathf.Sin(time * 3) * 22, 0);
        }
    }
}
