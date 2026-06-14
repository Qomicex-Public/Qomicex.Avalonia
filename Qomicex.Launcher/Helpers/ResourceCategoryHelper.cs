using System.Collections.Generic;
using Qomicex.Launcher.Models;

namespace Qomicex.Launcher.Helpers
{
    /// <summary>
    /// 将 Core CurseForge 各资源类型的 Category 枚举映射到本地化键和选项列表
    /// </summary>
    public static class ResourceCategoryHelper
    {
        /// <summary>获取指定资源类型的所有分类筛选项（含"全部"）</summary>
        public static List<CategoryFilterOption> GetCategoryFilters(ResourceType type)
        {
            var list = new List<CategoryFilterOption>
            {
                new(0, "Resource_Cat_All")  // 全部
            };

            list.AddRange(type switch
            {
                ResourceType.Mod => ModCategories,
                ResourceType.Modpack => ModpackCategories,
                ResourceType.Shader => ShaderCategories,
                ResourceType.Material => MaterialCategories,
                ResourceType.Map => MapCategories,
                _ => ModCategories
            });

            return list;
        }

        // ======================== 模组分类 ========================
        public static readonly List<CategoryFilterOption> ModCategories = new()
        {
            new(436, "Resource_CatMod_Food"),
            new(408, "Resource_CatMod_OresAndResources"),
            new(425, "Resource_CatMod_Miscellaneous"),
            new(427, "Resource_CatMod_ThermalExpansion"),
            new(424, "Resource_CatMod_Cosmetic"),
            new(5299, "Resource_CatMod_Education"),
            new(432, "Resource_CatMod_Buildcraft"),
            new(413, "Resource_CatMod_Processing"),
            new(428, "Resource_CatMod_TinkersConstruct"),
            new(423, "Resource_CatMod_MapAndInformation"),
            new(429, "Resource_CatMod_IndustrialCraft"),
            new(416, "Resource_CatMod_Farming"),
            new(412, "Resource_CatMod_Technology"),
            new(418, "Resource_CatMod_Genetics"),
            new(409, "Resource_CatMod_Structures"),
            new(411, "Resource_CatMod_Mobs"),
            new(419, "Resource_CatMod_Magic"),
            new(426, "Resource_CatMod_Addons"),
            new(410, "Resource_CatMod_Dimensions"),
            new(434, "Resource_CatMod_ArmorToolsWeapons"),
            new(406, "Resource_CatMod_WorldGen"),
            new(435, "Resource_CatMod_ServerUtility"),
            new(415, "Resource_CatMod_EnergyTransport"),
            new(4545, "Resource_CatMod_AppliedEnergistics2"),
            new(414, "Resource_CatMod_PlayerTransport"),
            new(417, "Resource_CatMod_Energy"),
            new(407, "Resource_CatMod_Biomes"),
            new(422, "Resource_CatMod_AdventureAndRpg"),
            new(433, "Resource_CatMod_Forestry"),
            new(421, "Resource_CatMod_ApiAndLibrary"),
            new(420, "Resource_CatMod_Storage"),
            new(4558, "Resource_CatMod_Redstone"),
            new(4485, "Resource_CatMod_BloodMagic"),
            new(430, "Resource_CatMod_ThaumCraft"),
            new(4843, "Resource_CatMod_Automation"),
            new(4671, "Resource_CatMod_TwitchIntegration"),
            new(4773, "Resource_CatMod_CraftTweaker"),
            new(4906, "Resource_CatMod_Mcreator"),
            new(5314, "Resource_CatMod_Kubejs"),
            new(5191, "Resource_CatMod_UtilityAndQol"),
            new(5232, "Resource_CatMod_Galacticraft"),
            new(6145, "Resource_CatMod_Skyblock"),
            new(6484, "Resource_CatMod_Create"),
            new(6954, "Resource_CatMod_IntegratedDynamics"),
            new(6814, "Resource_CatMod_Performance"),
            new(6821, "Resource_CatMod_BugFixes"),
            new(7669, "Resource_CatMod_TwilightForest"),
        };

        // ======================== 整合包分类 ========================
        public static readonly List<CategoryFilterOption> ModpackCategories = new()
        {
            new(4475, "Resource_CatModpack_AdventureAndRpg"),
            new(4487, "Resource_CatModpack_FtbOfficialPack"),
            new(4478, "Resource_CatModpack_Quests"),
            new(4481, "Resource_CatModpack_SmallOrLight"),
            new(4483, "Resource_CatModpack_CombatOrPvp"),
            new(4472, "Resource_CatModpack_Tech"),
            new(4474, "Resource_CatModpack_SciFi"),
            new(4479, "Resource_CatModpack_Hardcore"),
            new(4484, "Resource_CatModpack_Multiplayer"),
            new(4477, "Resource_CatModpack_MiniGame"),
            new(4482, "Resource_CatModpack_ExtraLarge"),
            new(4473, "Resource_CatModpack_Magic"),
            new(4736, "Resource_CatModpack_Skyblock"),
            new(4480, "Resource_CatModpack_MapBased"),
            new(4476, "Resource_CatModpack_Exploration"),
            new(5128, "Resource_CatModpack_VanillaAdd"),
            new(7418, "Resource_CatModpack_Horror"),
        };

        // ======================== 光影分类 ========================
        public static readonly List<CategoryFilterOption> ShaderCategories = new()
        {
            new(6555, "Resource_CatShader_Vanilla"),
            new(6554, "Resource_CatShader_Fantasy"),
            new(6553, "Resource_CatShader_Realistic"),
        };

        // ======================== 材质分类 ========================
        public static readonly List<CategoryFilterOption> MaterialCategories = new()
        {
            new(400, "Resource_CatMaterial_PhotoRealistic"),
            new(399, "Resource_CatMaterial_Steampunk"),
            new(403, "Resource_CatMaterial_Traditional"),
            new(398, "Resource_CatMaterial_x512AndHigher"),
            new(396, "Resource_CatMaterial_x128"),
            new(397, "Resource_CatMaterial_x256"),
            new(402, "Resource_CatMaterial_Medieval"),
            new(395, "Resource_CatMaterial_x64"),
            new(405, "Resource_CatMaterial_Miscellaneous"),
            new(394, "Resource_CatMaterial_x32"),
            new(393, "Resource_CatMaterial_x16"),
            new(404, "Resource_CatMaterial_Animated"),
            new(401, "Resource_CatMaterial_Modern"),
            new(4465, "Resource_CatMaterial_ModSupport"),
            new(5193, "Resource_CatMaterial_DataPacks"),
            new(5244, "Resource_CatMaterial_FontPacks"),
        };

        // ======================== 地图分类 ========================
        public static readonly List<CategoryFilterOption> MapCategories = new()
        {
            new(251, "Resource_CatMap_Parkour"),
            new(253, "Resource_CatMap_Survival"),
            new(249, "Resource_CatMap_Creation"),
            new(250, "Resource_CatMap_GameMap"),
            new(248, "Resource_CatMap_Adventure"),
            new(4464, "Resource_CatMap_ModdedWorld"),
            new(252, "Resource_CatMap_Puzzle"),
        };
    }
}
