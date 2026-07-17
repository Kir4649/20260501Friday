using Unity.Mathematics;
public static class MathExtensions
{
    /// <summary>
    /// 半径１以内の(Random Disk) 上のランダムな座標を取得する
    /// Y座標は常に0となるため、XZ平面上のランダムな座標を取得することができる
    /// </summary>
    /// <param name="self"></param>
    /// <returns>XZ表面上のランダムな座標</returns>
    public static float3 NextOnDisk(this ref Random self)
    {
        while (true)
        {
            //XとYに-1～1のランダムな値を取得する
            var v = self.NextFloat2(-1, 1);
            //円の外側だった場合は再抽選
            if(math.length(v) <= 1)
            {
                //flot2(x, y)をfloat3(x, 0, y)に変換して返す
                return math.float3(v.x, 0, v.y);
            }
        }
    }
    /// <summary>
    /// Y軸方向にランダムな角度(0 ～ 360度)の回転を生成する
    /// オブジェクトの向きをランダムにしたいときに利用
    /// </summary>
    /// <param name="self">乱数生成</param>
    /// <returns>ランダムなY軸回転 (quaternion)</returns>
    public static quaternion NextYRotation(this ref Random self)
     => quaternion.RotateY
        //0～2πラジアン(0～360度)の乱数を生成
        (self.NextFloat(math.PI * 2));
}
