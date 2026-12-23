// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using System;
using Object = UnityEngine.Object;
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

[InitializeOnLoad]
public class BuildShaderBundle
{
    static BuildShaderBundle()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static int s_WaitFrames = 0;

    private static void CheckTrigger()
    {
        string triggerPath = "Temp/build_shader_bundle.trigger";
        if (File.Exists(triggerPath))
        {
            try { File.Delete(triggerPath); } catch {}
            s_WaitFrames = 60;
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            return;
        }

        string triggerAndroidPath = "Temp/build_shader_android.trigger";
        if (File.Exists(triggerAndroidPath))
        {
            try { File.Delete(triggerAndroidPath); } catch {}
            BuildForAndroid();
            return;
        }

        string triggerWindowsPath = "Temp/build_shader_windows.trigger";
        if (File.Exists(triggerWindowsPath))
        {
            try { File.Delete(triggerWindowsPath); } catch {}
            BuildForWindows();
            return;
        }


        string refreshTrigger = "Temp/refresh.trigger";
        if (File.Exists(refreshTrigger))
        {
            try { File.Delete(refreshTrigger); } catch {}
            AssetDatabase.Refresh();
            return;
        }

        string fixAllUIShadersTrigger = "Temp/fix_all_ui_shaders.trigger";
        if (File.Exists(fixAllUIShadersTrigger))
        {
            try { File.Delete(fixAllUIShadersTrigger); } catch {}
            FixAllUIShaders.Run();
            return;
        }

        string inspectCharMatTrigger = "Temp/inspect_character_mat.trigger";
        if (File.Exists(inspectCharMatTrigger))
        {
            try { File.Delete(inspectCharMatTrigger); } catch {}
            InspectCharacterMat.Run();
            return;
        }

        string inspectJ3Trigger = "Temp/inspect_j3_scene.trigger";
        if (File.Exists(inspectJ3Trigger))
        {
            try { File.Delete(inspectJ3Trigger); } catch {}
            InspectJ3Scene.Run();
            return;
        }

        string triggerBuildFonts = "Temp/build_fonts.trigger";
        if (File.Exists(triggerBuildFonts))
        {
            try { File.Delete(triggerBuildFonts); } catch {}
            BuildFontBundles.Run();
            return;
        }

        string inspectGrassLightingTrigger = "Temp/inspect_grass_lighting.trigger";
        if (File.Exists(inspectGrassLightingTrigger))
        {
            try { File.Delete(inspectGrassLightingTrigger); } catch {}
            InspectGrassLighting.Run();
            return;
        }

        string inspectSceneViewTrigger = "Temp/inspect_sceneview.trigger";
        if (File.Exists(inspectSceneViewTrigger))
        {
            try { File.Delete(inspectSceneViewTrigger); } catch {}
            InspectSceneViewShadows.Run();
            return;
        }

        string findViewpointTrigger = "Temp/find_viewpoint.trigger";
        if (File.Exists(findViewpointTrigger))
        {
            try { File.Delete(findViewpointTrigger); } catch {}
            FindUserViewpoint.Run();
            return;
        }

        string renderExactSvTrigger = "Temp/render_exact_sv.trigger";
        if (File.Exists(renderExactSvTrigger))
        {
            try { File.Delete(renderExactSvTrigger); } catch {}
            RenderExactSceneView.Run();
            return;
        }

        string inspectWeaponEffectsTrigger = "Temp/inspect_weapon_effects.trigger";
        if (File.Exists(inspectWeaponEffectsTrigger))
        {
            try { File.Delete(inspectWeaponEffectsTrigger); } catch {}
            InspectWeaponEffects.Run();
            return;
        }
        string inspectLivePlayerTrigger = "Temp/inspect_live_player.trigger";
        if (File.Exists(inspectLivePlayerTrigger))
        {
            try { File.Delete(inspectLivePlayerTrigger); } catch {}
            InspectLivePlayer.Run();
            return;
        }

        string inspectPinkTrigger = "Temp/inspect_pink.trigger";
        if (File.Exists(inspectPinkTrigger))
        {
            try { File.Delete(inspectPinkTrigger); } catch {}
            InspectPink.Run();
            return;
        }

        string inspectCamDetailTrigger = "Temp/inspect_cam_detail.trigger";
        if (File.Exists(inspectCamDetailTrigger))
        {
            try { File.Delete(inspectCamDetailTrigger); } catch {}
            InspectCameraDetail.Run();
            return;
        }

        string findPinkRendTrigger = "Temp/find_pink_rend.trigger";
        if (File.Exists(findPinkRendTrigger))
        {
            try { File.Delete(findPinkRendTrigger); } catch {}
            FindPinkRenderers.Run();
            return;
        }

        string inspectMatPropsDeepTrigger = "Temp/inspect_mat_props_deep.trigger";
        if (File.Exists(inspectMatPropsDeepTrigger))
        {
            try { File.Delete(inspectMatPropsDeepTrigger); } catch {}
            InspectMatPropsDeep.Run();
            return;
        }

        string testShaderErrorsTrigger = "Temp/test_shader_errors.trigger";
        if (File.Exists(testShaderErrorsTrigger))
        {
            try { File.Delete(testShaderErrorsTrigger); } catch {}
            TestShaderErrors.Run();
            return;
        }

        string checkShaderOriginTrigger = "Temp/check_shader_origin.trigger";
        if (File.Exists(checkShaderOriginTrigger))
        {
            try { File.Delete(checkShaderOriginTrigger); } catch {}
            CheckShaderAssetOrigin.Run();
            return;
        }

        string diagExactShadowTrigger = "Temp/diagnose_exact_shadow.trigger";
        if (File.Exists(diagExactShadowTrigger))
        {
            try { File.Delete(diagExactShadowTrigger); } catch {}
            DiagnoseExactShadow.Run();
            return;
        }

        string inspectAllTerrainMatsTrigger = "Temp/inspect_all_terrain_mats.trigger";
        if (File.Exists(inspectAllTerrainMatsTrigger))
        {
            try { File.Delete(inspectAllTerrainMatsTrigger); } catch {}
            InspectAllTerrainMaterials.Run();
            return;
        }

        string inspectSubmeshDetailsTrigger = "Temp/inspect_submesh_details.trigger";
        if (File.Exists(inspectSubmeshDetailsTrigger))
        {
            try { File.Delete(inspectSubmeshDetailsTrigger); } catch {}
            InspectCombinedMeshDetails.Run();
            return;
        }

        string inspectMeshGeomTrigger = "Temp/inspect_mesh_geom.trigger";
        if (File.Exists(inspectMeshGeomTrigger))
        {
            try { File.Delete(inspectMeshGeomTrigger); } catch {}
            InspectMeshGeometry.Run();
            return;
        }

        string findSandDriftsTrigger = "Temp/find_sand_drifts.trigger";
        if (File.Exists(findSandDriftsTrigger))
        {
            try { File.Delete(findSandDriftsTrigger); } catch {}
            FindSandDrifts.Run();
            return;
        }

        string inspectSpawnPlatTrigger = "Temp/inspect_spawn_platform.trigger";
        if (File.Exists(inspectSpawnPlatTrigger))
        {
            try { File.Delete(inspectSpawnPlatTrigger); } catch {}
            InspectSpawnPlatform.Run();
            return;
        }

        string inspectTexColorsTrigger = "Temp/inspect_tex_colors.trigger";
        if (File.Exists(inspectTexColorsTrigger))
        {
            try { File.Delete(inspectTexColorsTrigger); } catch {}
            InspectTextureColors.Run();
            return;
        }

        string renderSpawnCamTrigger = "Temp/render_spawn_cam.trigger";
        if (File.Exists(renderSpawnCamTrigger))
        {
            try { File.Delete(renderSpawnCamTrigger); } catch {}
            RenderSpawnCamera.Run();
            return;
        }

        string findWhatIsSandTrigger = "Temp/find_what_is_sand.trigger";
        if (File.Exists(findWhatIsSandTrigger))
        {
            try { File.Delete(findWhatIsSandTrigger); } catch {}
            FindWhatIsThatSand.Run();
            return;
        }

        string inspectLMDetailsTrigger = "Temp/inspect_lm_details.trigger";
        if (File.Exists(inspectLMDetailsTrigger))
        {
            try { File.Delete(inspectLMDetailsTrigger); } catch {}
            InspectLMTextureDetails.Run();
            return;
        }

        string inspectChushengMeshTrigger = "Temp/inspect_chusheng_mesh.trigger";
        if (File.Exists(inspectChushengMeshTrigger))
        {
            try { File.Delete(inspectChushengMeshTrigger); } catch {}
            InspectChushengdianMesh.Run();
            return;
        }

        string inspectMixChannelsTrigger = "Temp/inspect_mix_channels.trigger";
        if (File.Exists(inspectMixChannelsTrigger))
        {
            try { File.Delete(inspectMixChannelsTrigger); } catch {}
            InspectMixTextureChannels.Run();
            return;
        }

        string fixMixImportersTrigger = "Temp/fix_mix_importers.trigger";
        if (File.Exists(fixMixImportersTrigger))
        {
            try { File.Delete(fixMixImportersTrigger); } catch {}
            FixMixTextureImporter.Run();
            return;
        }

        string analyzeOrientationTrigger = "Temp/analyze_orientation.trigger";
        if (File.Exists(analyzeOrientationTrigger))
        {
            try { File.Delete(analyzeOrientationTrigger); } catch {}
            AnalyzeOrientationAndLightmap.Run();
            return;
        }

        string inspectSubTerrainAssignTrigger = "Temp/inspect_sub_terrain_assign.trigger";
        if (File.Exists(inspectSubTerrainAssignTrigger))
        {
            try { File.Delete(inspectSubTerrainAssignTrigger); } catch {}
            InspectSubTerrainMeshAssignment.Run();
            return;
        }

        string findRoadObjectsTrigger = "Temp/find_road_objects.trigger";
        if (File.Exists(findRoadObjectsTrigger))
        {
            try { File.Delete(findRoadObjectsTrigger); } catch {}
            FindAllRoadObjects.Run();
            return;
        }

        string inspect43Trigger = "Temp/inspect_43.trigger";
        if (File.Exists(inspect43Trigger))
        {
            try { File.Delete(inspect43Trigger); } catch {}
            InspectCombined43.Run();
            return;
        }

        string inspect37Trigger = "Temp/inspect_37.trigger";
        if (File.Exists(inspect37Trigger))
        {
            try { File.Delete(inspect37Trigger); } catch {}
            InspectCombined37.Run();
            return;
        }

        string testHypTrigger = "Temp/test_hyp.trigger";
        if (File.Exists(testHypTrigger))
        {
            try { File.Delete(testHypTrigger); } catch {}
            TestMeshHypothesis.Run();
            return;
        }

        string testSubmeshTrigger = "Temp/test_submesh.trigger";
        if (File.Exists(testSubmeshTrigger))
        {
            try { File.Delete(testSubmeshTrigger); } catch {}
            TestSubmeshRender.Run();
            return;
        }

        string inspectIndivTrigger = "Temp/inspect_indiv.trigger";
        if (File.Exists(inspectIndivTrigger))
        {
            try { File.Delete(inspectIndivTrigger); } catch {}
            InspectIndividualTerrainAssets.Run();
            return;
        }

        string fixTerrainMeshesTrigger = "Temp/fix_terrain_meshes.trigger";
        if (File.Exists(fixTerrainMeshesTrigger))
        {
            try { File.Delete(fixTerrainMeshesTrigger); } catch {}
            FixTerrainMeshes.Run();
            return;
        }

        string checkHoleTrigger = "Temp/check_hole.trigger";
        if (File.Exists(checkHoleTrigger))
        {
            try { File.Delete(checkHoleTrigger); } catch {}
            CheckHoleChunks.Run();
            return;
        }

        string matchSubmeshesTrigger = "Temp/match_submeshes.trigger";
        if (File.Exists(matchSubmeshesTrigger))
        {
            try { File.Delete(matchSubmeshesTrigger); } catch {}
            MatchTerrainSubmeshes.Run();
            return;
        }

        string extractMeshesTrigger = "Temp/extract_meshes.trigger";
        if (File.Exists(extractMeshesTrigger))
        {
            try { File.Delete(extractMeshesTrigger); } catch {}
            ExtractTerrainMeshes.Run();
            return;
        }

        string renderMatchViewTrigger = "Temp/render_match_view.trigger";
        if (File.Exists(renderMatchViewTrigger))
        {
            try { File.Delete(renderMatchViewTrigger); } catch {}
            RenderUserMatchView.Run();
            return;
        }

        string diagBlendingTrigger = "Temp/diag_blending.trigger";
        if (File.Exists(diagBlendingTrigger))
        {
            try { File.Delete(diagBlendingTrigger); } catch {}
            DiagnoseBlending.Run();
            return;
        }

        string findLocTrigger = "Temp/find_loc.trigger";
        if (File.Exists(findLocTrigger))
        {
            try { File.Delete(findLocTrigger); } catch {}
            FindPlayerSceneLocation.Run();
            return;
        }

        string inspectMixPatchTrigger = "Temp/inspect_mix_patch.trigger";
        if (File.Exists(inspectMixPatchTrigger))
        {
            try { File.Delete(inspectMixPatchTrigger); } catch {}
            InspectMixPatch.Run();
            return;
        }

        string findMixBoundsTrigger = "Temp/find_mix_bounds.trigger";
        if (File.Exists(findMixBoundsTrigger))
        {
            try { File.Delete(findMixBoundsTrigger); } catch {}
            FindMixPixelLocations.Run();
            return;
        }

        string checkAllChunkUVsTrigger = "Temp/check_all_chunk_uvs.trigger";
        if (File.Exists(checkAllChunkUVsTrigger))
        {
            try { File.Delete(checkAllChunkUVsTrigger); } catch {}
            CheckAllChunkUVs.Run();
            return;
        }

        string inspectGridTrigger = "Temp/inspect_grid.trigger";
        if (File.Exists(inspectGridTrigger))
        {
            try { File.Delete(inspectGridTrigger); } catch {}
            InspectTerrainControlGrid.Run();
            return;
        }

        string findUserVp2Trigger = "Temp/find_vp2.trigger";
        if (File.Exists(findUserVp2Trigger))
        {
            try { File.Delete(findUserVp2Trigger); } catch {}
            FindUserViewpoint2.Run();
            return;
        }

        string inspect585Trigger = "Temp/inspect_585.trigger";
        if (File.Exists(inspect585Trigger))
        {
            try { File.Delete(inspect585Trigger); } catch {}
            InspectChunks585And609.Run();
            return;
        }

        string checkSourceMeshTrigger = "Temp/check_source_mesh.trigger";
        if (File.Exists(checkSourceMeshTrigger))
        {
            try { File.Delete(checkSourceMeshTrigger); } catch {}
            CheckChunkSourceMesh.Run();
            return;
        }

        string testFragTrigger = "Temp/test_frag.trigger";
        if (File.Exists(testFragTrigger))
        {
            try { File.Delete(testFragTrigger); } catch {}
            TestFragOutput.Run();
            return;
        }

        string renderDuneTrigger = "Temp/render_dune.trigger";
        if (File.Exists(renderDuneTrigger))
        {
            try { File.Delete(renderDuneTrigger); } catch {}
            RenderDuneView.Run();
            return;
        }

        string inspectDuneTrigger = "Temp/inspect_dune.trigger";
        if (File.Exists(inspectDuneTrigger))
        {
            try { File.Delete(inspectDuneTrigger); } catch {}
            InspectDuneChunks.Run();
            return;
        }

        string inspectAllMapsTerrainTrigger = "Temp/inspect_all_maps_terrain.trigger";
        if (File.Exists(inspectAllMapsTerrainTrigger))
        {
            try { File.Delete(inspectAllMapsTerrainTrigger); } catch {}
            InspectAllMapsTerrain.Run();
            return;
        }

        string setupBoundsTrigger = "Temp/setup_materials_bounds.trigger";
        if (File.Exists(setupBoundsTrigger))
        {
            try { File.Delete(setupBoundsTrigger); } catch {}
            SetupTerrainMaterialsBounds.Run();
            return;
        }

        string renderExactUserTrigger = "Temp/render_user_exact.trigger";
        if (File.Exists(renderExactUserTrigger))
        {
            try { File.Delete(renderExactUserTrigger); } catch {}
            RenderUserExactPerspective.Run();
            return;
        }

        string inspectMeshesTrigger = "Temp/inspect_maps_meshes.trigger";
        if (File.Exists(inspectMeshesTrigger))
        {
            try { File.Delete(inspectMeshesTrigger); } catch {}
            InspectAllMapsTerrainMeshes.Run();
            return;
        }

        string testMatchingTrigger = "Temp/test_matching_all.trigger";
        if (File.Exists(testMatchingTrigger))
        {
            try { File.Delete(testMatchingTrigger); } catch {}
            TestSubmeshMatchingAllMaps.Run();
            return;
        }

        string extractAllTerrainTrigger = "Temp/extract_all_terrain.trigger";
        if (File.Exists(extractAllTerrainTrigger))
        {
            try { File.Delete(extractAllTerrainTrigger); } catch {}
            ExtractAndAssignAllTerrainScenes.Run();
            return;
        }






        string sampleDuneMixTrigger = "Temp/sample_dune_mix.trigger";
        if (File.Exists(sampleDuneMixTrigger))
        {
            try { File.Delete(sampleDuneMixTrigger); } catch {}
            SampleDuneMixTexture.Run();
            return;
        }

        string exportMixWindowTrigger = "Temp/export_mix_win.trigger";
        if (File.Exists(exportMixWindowTrigger))
        {
            try { File.Delete(exportMixWindowTrigger); } catch {}
            ExportMixWindow.Run();
            return;
        }

        string inspectCropsTrigger = "Temp/inspect_crops.trigger";
        if (File.Exists(inspectCropsTrigger))
        {
            try { File.Delete(inspectCropsTrigger); } catch {}
            InspectUserScreenshotCrops.Run();
            return;
        }

        string checkDuneSourcesTrigger = "Temp/check_dune_sources.trigger";
        if (File.Exists(checkDuneSourcesTrigger))
        {
            try { File.Delete(checkDuneSourcesTrigger); } catch {}
            CheckDuneChunkSources.Run();
            return;
        }

        string findExactCamTrigger = "Temp/find_exact_cam.trigger";
        if (File.Exists(findExactCamTrigger))
        {
            try { File.Delete(findExactCamTrigger); } catch {}
            FindExactUserCam.Run();
            return;
        }

                string expJ2Trigger = "Temp/export_j2_lm.trigger";
        if (File.Exists(expJ2Trigger))
        {
            try { File.Delete(expJ2Trigger); } catch {}
            ExportJ2LM.Export();
            return;
        }
                string inspectJ2Shadows = "Temp/inspect_j2_shadows.trigger";
        if (File.Exists(inspectJ2Shadows))
        {
            try { File.Delete(inspectJ2Shadows); } catch {}
            InspectJ2ShadowSources.Inspect();
            return;
        }
                string checkLMScale = "Temp/check_lm_scale.trigger";
        if (File.Exists(checkLMScale))
        {
            try { File.Delete(checkLMScale); } catch {}
            CheckTerrainLMScale.Run();
            return;
        }
                string checkUV = "Temp/check_uv.trigger";
        if (File.Exists(checkUV))
        {
            try { File.Delete(checkUV); } catch {}
            CheckTerrainMeshUV.Run();
            return;
        }
                string findPlat = "Temp/find_plat.trigger";
        if (File.Exists(findPlat))
        {
            try { File.Delete(findPlat); } catch {}
            FindJ2Platform.Run();
            return;
        }
                string checkMat = "Temp/check_mat.trigger";
        if (File.Exists(checkMat))
        {
            try { File.Delete(checkMat); } catch {}
            CheckTerrainMat.Run();
            return;
        }
                string testSD = "Temp/test_shadow_dist.trigger";
        if (File.Exists(testSD))
        {
            try { File.Delete(testSD); } catch {}
            TestShadowDistance.Run();
            return;
        }

        string inspectTerrainMeshes = "Temp/inspect_terrain_meshes.trigger";
        if (File.Exists(inspectTerrainMeshes))
        {
            try { File.Delete(inspectTerrainMeshes); } catch {}
            InspectTerrainMeshes.Run();
            return;
        }

        string inspectJ3LM = "Temp/inspect_j3_lm.trigger";
        if (File.Exists(inspectJ3LM))
        {
            try { File.Delete(inspectJ3LM); } catch {}
            InspectJ3LMDistribution.Run();
            return;
        }

        string inspectTerrainHierarchy = "Temp/inspect_terrain_hierarchy.trigger";
        if (File.Exists(inspectTerrainHierarchy))
        {
            try { File.Delete(inspectTerrainHierarchy); } catch {}
            InspectTerrainHierarchy.Run();
            return;
        }

        string inspectTrigger = "Temp/inspect_bundles.trigger";
        if (File.Exists(inspectTrigger))
        {
            try { File.Delete(inspectTrigger); } catch {}
            ShaderDiagnostic.InspectModelBundles();
            return;
        }

        string diagTrigger = "Temp/diagnose_shaders.trigger";
        if (File.Exists(diagTrigger))
        {
            try { File.Delete(diagTrigger); } catch {}
            ShaderDiagnostic.RunDiagnosis();
            return;
        }

        string diagScenesTrigger = "Temp/diag_scenes.trigger";
        if (File.Exists(diagScenesTrigger))
        {
            try { File.Delete(diagScenesTrigger); } catch {}
            SceneDiagnostic.InspectScenesDeeply();
            return;
        }

        string openMainTrigger = "Temp/open_main.trigger";
        if (File.Exists(openMainTrigger))
        {
            try { File.Delete(openMainTrigger); } catch {}
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Client/Main.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
            return;
        }

        string openJ2Trigger = "Temp/open_j2.trigger";
        if (File.Exists(openJ2Trigger))
        {
            try { File.Delete(openJ2Trigger); } catch {}
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
            return;
        }


        string openJ11Trigger = "Temp/open_j11.trigger";
        if (File.Exists(openJ11Trigger))
        {
            try { File.Delete(openJ11Trigger); } catch {}
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ResolveScenePath("J11"), UnityEditor.SceneManagement.OpenSceneMode.Single);
            return;
        }

        string openJ10Trigger = "Temp/open_j10.trigger";
        if (File.Exists(openJ10Trigger))
        {
            try { File.Delete(openJ10Trigger); } catch {}
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ResolveScenePath("J10"), UnityEditor.SceneManagement.OpenSceneMode.Single);
            return;
        }

        string openJ9Trigger = "Temp/open_j9.trigger";
        if (File.Exists(openJ9Trigger))
        {
            try { File.Delete(openJ9Trigger); } catch {}
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ResolveScenePath("J9"), UnityEditor.SceneManagement.OpenSceneMode.Single);
            return;
        }

        string fixSkyMatsTrigger = "Temp/fix_sky_materials.trigger";
        if (File.Exists(fixSkyMatsTrigger))
        {
            try { File.Delete(fixSkyMatsTrigger); } catch {}
            FixSkyMaterials();
            return;
        }

        string inspectSkyTrigger = "Temp/inspect_sky.trigger";
        if (File.Exists(inspectSkyTrigger))
        {
            try { File.Delete(inspectSkyTrigger); } catch {}
            InspectSkyScenes();
            return;
        }

        string renderCamTrigger = "Temp/render_cam.trigger";
        if (File.Exists(renderCamTrigger))
        {
            try { File.Delete(renderCamTrigger); } catch {}
            Camera cam = Camera.main;
            if (cam == null) cam = Object.FindObjectOfType<Camera>();
            if (cam != null)
            {
                RenderTexture rt = new RenderTexture(960, 540, 24);
                RenderTexture prev = cam.targetTexture;
                cam.targetTexture = rt;
                cam.Render();
                cam.targetTexture = prev;
                RenderTexture.active = rt;
                Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                byte[] png = tex.EncodeToPNG();
                File.WriteAllBytes("Temp/cam_render.png", png);
                Object.DestroyImmediate(tex);
                Object.DestroyImmediate(rt);
                Debug.Log("[BuildShaderBundle] Rendered scene camera to Temp/cam_render.png");
            }
            return;
        }

        string inspectWaterTrigger = "Temp/inspect_water.trigger";
        if (File.Exists(inspectWaterTrigger))
        {
            try { File.Delete(inspectWaterTrigger); } catch {}
            InspectWaterScenes();
            return;
        }

        string testInfoTrigger = "Temp/test_bundle_info.trigger";
        if (File.Exists(testInfoTrigger))
        {
            try { File.Delete(testInfoTrigger); } catch {}
            UEEngine.UEBundleInfoMap map = new UEEngine.UEBundleInfoMap();
            bool ok = map.LoadFromPath("Assets/Editor/BundleManifests/BundleInfo.bytes");
            List<string> initBundles = new List<string>();
            for (int i = 0; i < map.GetCount(); i++)
            {
                var b = map.GetBundleByIndex(i);
                if (b.NeedLoadInInit(UEEngine.RESOURCE_LOADING_LEVEL.COMMONLY))
                {
                    initBundles.Add(string.Format("{0} (state={1}, stay={2})", b.BundleName, b.BundleState, b.StayType));
                }
            }
            File.WriteAllLines("Temp/init_bundles.txt", initBundles.ToArray());
            Debug.Log("[BuildShaderBundle] Total init bundles: " + initBundles.Count);
            File.WriteAllText("Temp/test_bundle_info.txt", "Total init bundles: " + initBundles.Count);
        }

        string shotTrigger = "Temp/screenshot.trigger";
        if (File.Exists(shotTrigger))
        {
            try { File.Delete(shotTrigger); } catch {}
            string shotFile = "Temp/screenshot.png";
            ScreenCapture.CaptureScreenshot(shotFile);
            Debug.Log("[BuildShaderBundle] Captured screenshot to " + shotFile);
            return;
        }

        string inspectLiveTrigger = "Temp/inspect_live.trigger";
        if (File.Exists(inspectLiveTrigger))
        {
            try { File.Delete(inspectLiveTrigger); } catch {}
            InspectLiveScene();
            InspectLiveWeapon.Run();
            return;
        }

        string clickOkTrigger = "Temp/click_ok.trigger";
        if (File.Exists(clickOkTrigger))
        {
            try { File.Delete(clickOkTrigger); } catch {}
            ClickOk();
            return;
        }

        string fixAllLiveTrigger = "Temp/fix_all_live.trigger";
        if (File.Exists(fixAllLiveTrigger))
        {
            try { File.Delete(fixAllLiveTrigger); } catch {}
            FixAllLive();
            return;
        }

        string checkShadersTrigger = "Temp/check_shaders.trigger";
        if (File.Exists(checkShadersTrigger))
        {
            try { File.Delete(checkShadersTrigger); } catch {}
            CheckAllShaderErrors.Run();
            return;
        }

        string testPianTrigger = "Temp/test_weapon_pian.trigger";
        if (File.Exists(testPianTrigger))
        {
            try { File.Delete(testPianTrigger); } catch {}
            TestRenderWeaponPian.Run();
            return;
        }

        string testBundlePianTrigger = "Temp/test_bundle_pian.trigger";
        if (File.Exists(testBundlePianTrigger))
        {
            try { File.Delete(testBundlePianTrigger); } catch {}
            TestBundleWeaponPian.Run();
            return;
        }

        string testFullWeaponTrigger = "Temp/test_full_weapon.trigger";
        if (File.Exists(testFullWeaponTrigger))
        {
            try { File.Delete(testFullWeaponTrigger); } catch {}
            TestRenderFullWeapon.Run();
            return;
        }

        string inspectParticlesTrigger = "Temp/inspect_particles.trigger";
        if (File.Exists(inspectParticlesTrigger))
        {
            try { File.Delete(inspectParticlesTrigger); } catch {}
            InspectPrefabParticles.Run();
            return;
        }

        string testFixSlotTrigger = "Temp/test_fix_slot.trigger";
        if (File.Exists(testFixSlotTrigger))
        {
            try { File.Delete(testFixSlotTrigger); } catch {}
            TestFixParticleSlot.Run();
            return;
        }

        string statusTrigger = "Temp/status.trigger";
        if (File.Exists(statusTrigger))
        {
            try { File.Delete(statusTrigger); } catch {}
            string statusInfo = string.Format("isPlaying={0}, isPaused={1}, isCompiling={2}, scene={3}",
                EditorApplication.isPlaying, EditorApplication.isPaused, EditorApplication.isCompiling,
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path);
            File.WriteAllText("Temp/status.txt", statusInfo);
            Debug.Log("[BuildShaderBundle] Status: " + statusInfo);
            return;
        }

        string stopTrigger = "Temp/stop_game.trigger";
        if (File.Exists(stopTrigger))
        {
            try { File.Delete(stopTrigger); } catch {}
            Debug.Log("[BuildShaderBundle] stopTrigger received. Setting isPlaying = false.");
            EditorApplication.isPlaying = false;
            return;
        }

        string playTrigger = "Temp/play_game.trigger";
        if (File.Exists(playTrigger))
        {
            try { File.Delete(playTrigger); } catch {}
            Debug.Log("[BuildShaderBundle] playTrigger received. Current isPlaying = " + EditorApplication.isPlaying);
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }
            else
            {
                EditorApplication.isPlaying = true;
            }
            return;
        }

        string clickLoginTrigger = "Temp/click_login.trigger";
        if (File.Exists(clickLoginTrigger))
        {
            try { File.Delete(clickLoginTrigger); } catch {}
            var dlgLogin = Object.FindObjectOfType<DlgLogin>();
            if (dlgLogin != null)
            {
                Debug.Log("[BuildShaderBundle] Calling dlgLogin.OnLoginButtonClick()");
                dlgLogin.OnLoginButtonClick();
            }
            return;
        }

        string clickRegisterTrigger = "Temp/click_register.trigger";
        if (File.Exists(clickRegisterTrigger))
        {
            try { File.Delete(clickRegisterTrigger); } catch {}
            var dlgLogin = Object.FindObjectOfType<DlgLogin>();
            if (dlgLogin != null)
            {
                Debug.Log("[BuildShaderBundle] Calling dlgLogin.OnRegisterButtonClick()");
                dlgLogin.OnRegisterButtonClick();
            }
            return;
        }

        string clickStartGameTrigger = "Temp/click_start_game.trigger";
        if (File.Exists(clickStartGameTrigger))
        {
            try { File.Delete(clickStartGameTrigger); } catch {}
            var dlgSelect = Object.FindObjectOfType<DlgSelectRole>();
            if (dlgSelect != null)
            {
                Debug.Log("[BuildShaderBundle] Calling dlgSelect.EnterGameBtnOnClick()");
                var method = typeof(DlgSelectRole).GetMethod("EnterGameBtnOnClick", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (method != null) method.Invoke(dlgSelect, null);
                else if (dlgSelect._enterGame != null) dlgSelect._enterGame.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
            }
            return;
        }

        if (s_WaitFrames > 0)
        {
            s_WaitFrames--;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || s_WaitFrames > 0)
            {
                return;
            }
            if (EditorUtility.scriptCompilationFailed)
            {
                Debug.LogError("Compilation failed, cannot build bundle!");
                return;
            }
            BuildBundleForTarget(EditorUserBuildSettings.activeBuildTarget);
        }
    }

    [MenuItem("Tools/Build Shader Bundle (Windows)")]
    public static void BuildForWindows()
    {
        BuildBundleForTarget(BuildTarget.StandaloneWindows64);
        BuildBundleForTarget(BuildTarget.StandaloneWindows);
    }

    [MenuItem("Tools/Build Shader Bundle (Android)")]
    public static void BuildForAndroid()
    {
        BuildBundleForTarget(BuildTarget.Android);
    }

    public static void BuildBundleForTarget(BuildTarget target)
    {
        string logFile = "Temp/BuildShaderBundle.log";
        List<string> logLines = new List<string>();
        logLines.Add(string.Format("=== BUILDING SHADER BUNDLE FOR: {0} ===", target));

        string shaderDir = "Assets/Resources/shader";
        string[] shaderFiles = Directory.GetFiles(shaderDir, "*.shader", SearchOption.AllDirectories);

        List<string> assetList = new List<string>();
        foreach (string f in shaderFiles)
        {
            string p = f.Replace('\\', '/');
            assetList.Add(p);
        }

        string msg = string.Format("Collected {0} shaders for bundle", assetList.Count);
        Debug.Log(msg);
        logLines.Add(msg);

        string outDir = "Temp/Bundles/" + target.ToString();
        if (!Directory.Exists(outDir))
        {
            Directory.CreateDirectory(outDir);
        }

        AssetBundleBuild[] builds = new AssetBundleBuild[1];
        builds[0].assetBundleName = "assets&resources&shader.bundle";
        builds[0].assetNames = assetList.ToArray();

        var manifest = BuildPipeline.BuildAssetBundles(outDir, builds, BuildAssetBundleOptions.ForceRebuildAssetBundle, target);
        if (manifest == null)
        {
            string err = "BuildPipeline.BuildAssetBundles FAILED!";
            Debug.LogError(err);
            logLines.Add(err);
            File.WriteAllLines(logFile, logLines.ToArray());
            return;
        }

        string successMsg = "BuildAssetBundles SUCCEEDED for " + target;
        Debug.Log(successMsg);
        logLines.Add(successMsg);

        string builtBundlePath = Path.Combine(outDir, "assets&resources&shader.bundle");
        if (File.Exists(builtBundlePath))
        {
            long len = new FileInfo(builtBundlePath).Length;
            string sizeMsg = "Built bundle size: " + len + " bytes";
            Debug.Log(sizeMsg);
            logLines.Add(sizeMsg);

            // Compute MD5
            string md5 = "";
            using (var md5Alg = System.Security.Cryptography.MD5.Create())
            {
                using (var stream = File.OpenRead(builtBundlePath))
                {
                    byte[] hash = md5Alg.ComputeHash(stream);
                    md5 = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
            }

            // Update BundleInfo.bytes
            string bundleInfoPath = Path.Combine(outDir, "BundleInfo.bytes");
            string userProfile = System.Environment.GetEnvironmentVariable("USERPROFILE");
            string updateDir = Path.Combine(userProfile, @"AppData\LocalLow\PathXG\Sword and Magic_ Legacy\Update");
            string appDataBundleInfo = Path.Combine(updateDir, "BundleInfo.bytes");
            string srcBundleInfo = File.Exists(bundleInfoPath) ? bundleInfoPath : (File.Exists(appDataBundleInfo) ? appDataBundleInfo : "Assets/Editor/BundleManifests/BundleInfo.bytes");
            
            if (File.Exists(srcBundleInfo))
            {
                try
                {
                    var map = new UEEngine.UEBundleInfoMap();
                    if (map.LoadFromPath(srcBundleInfo))
                    {
                        var b = map.GetBundle("assets&resources&shader.bundle");
                        if (b != null)
                        {
                            b.Size = (int)len;
                            b.MD5 = md5;
                            map.SaveToPath(bundleInfoPath, 7);
                            string bMsg = "Updated BundleInfo.bytes: size=" + len + ", md5=" + md5;
                            Debug.Log(bMsg);
                            logLines.Add(bMsg);
                            if (Directory.Exists(updateDir))
                            {
                                File.Copy(bundleInfoPath, appDataBundleInfo, true);
                                logLines.Add("Deployed BundleInfo.bytes to: " + appDataBundleInfo);
                            }
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    logLines.Add("Error updating BundleInfo: " + ex.Message);
                }
            }

            // Deploy to AppData LocalLow if directory exists
            if (Directory.Exists(updateDir))
            {
                string targetPath = Path.Combine(updateDir, "assets&resources&shader.bundle");
                string backupPath = Path.Combine(updateDir, "assets&resources&shader.bundle.bak");
                if (File.Exists(targetPath) && !File.Exists(backupPath))
                {
                    File.Copy(targetPath, backupPath);
                    string bakMsg = "Backed up old bundle to: " + backupPath;
                    Debug.Log(bakMsg);
                    logLines.Add(bakMsg);
                }
                File.Copy(builtBundlePath, targetPath, true);
                string deployMsg = "Successfully deployed built bundle to: " + targetPath;
                Debug.Log(deployMsg);
                logLines.Add(deployMsg);
            }
            else
            {
                string warn = "Update dir not found: " + updateDir;
                Debug.LogWarning(warn);
                logLines.Add(warn);
            }

            if (target == BuildTarget.Android || target == BuildTarget.StandaloneWindows || target == BuildTarget.StandaloneWindows64)
            {
                string streamingPath = Path.Combine(Application.streamingAssetsPath, "assets&resources&shader.bundle");
                File.Copy(builtBundlePath, streamingPath, true);
                string saDeployMsg = "Successfully deployed built bundle to StreamingAssets: " + streamingPath;
                Debug.Log(saDeployMsg);
                logLines.Add(saDeployMsg);
            }
        }
        else
        {
            string err = "Built bundle not found at: " + builtBundlePath;
            Debug.LogError(err);
            logLines.Add(err);
        }

        File.WriteAllLines(logFile, logLines.ToArray());
    }

    public static void InspectLiveScene()
    {
        List<string> lines = new List<string>();
        lines.Add("=== LIVE SCENE INSPECTION ===");
        lines.Add("Active scene: " + UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path);
        
        Material sky = RenderSettings.skybox;
        lines.Add("RenderSettings.skybox: " + (sky != null ? sky.name + " (shader: " + (sky.shader != null ? sky.shader.name : "null") + ", supported: " + (sky.shader != null && sky.shader.isSupported) + ")" : "null"));
        lines.Add("RenderSettings.ambientLight: " + RenderSettings.ambientLight);

        Camera[] cams = Camera.allCameras;
        lines.Add("Total cameras: " + cams.Length);
        foreach (Camera c in cams)
        {
            lines.Add(string.Format("CAMERA: '{0}' (active={1}, enabled={2}, clearFlags={3}, bg={4}, cullingMask={5}, depth={6}, targetTex={7})",
                c.name, c.gameObject.activeInHierarchy, c.enabled, c.clearFlags, c.backgroundColor, c.cullingMask, c.depth, c.targetTexture != null ? c.targetTexture.name : "null"));
            
            MonoBehaviour[] comps = c.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour comp in comps)
            {
                if (comp != null)
                {
                    lines.Add("  Comp: " + comp.GetType().FullName + " (enabled=" + comp.enabled + ")");
                    var fields = comp.GetType().GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    foreach (var f in fields)
                    {
                        if (typeof(Material).IsAssignableFrom(f.FieldType))
                        {
                            Material fm = f.GetValue(comp) as Material;
                            if (fm != null)
                            {
                                lines.Add(string.Format("    Mat Field {0}: {1} (shader: {2}, supp: {3})",
                                    f.Name, fm.name, fm.shader != null ? fm.shader.name : "null", fm.shader != null && fm.shader.isSupported));
                            }
                        }
                    }
                }
            }
        }

        Renderer[] rends = Object.FindObjectsOfType<Renderer>();
        lines.Add("Total renderers in scene: " + rends.Length);
        int brokenRends = 0;
        foreach (Renderer r in rends)
        {
            bool isBroken = false;
            string matInfo = "";
            Material[] mats = r.sharedMaterials;
            if (mats != null)
            {
                foreach (Material m in mats)
                {
                    if (m == null)
                    {
                        matInfo += "[NULL_MAT] ";
                        isBroken = true;
                    }
                    else
                    {
                        string sname = m.shader != null ? m.shader.name : "null";
                        bool supp = m.shader != null && m.shader.isSupported;
                        matInfo += string.Format("[{0}|{1}|supp:{2}] ", m.name, sname, supp);
                        if (m.shader == null || sname == "Hidden/InternalErrorShader" || !supp)
                        {
                            isBroken = true;
                        }
                    }
                }
            }
            if (isBroken)
            {
                brokenRends++;
                lines.Add(string.Format("BROKEN RENDERER: '{0}' (active={1}, layer={2}, enabled={3}) -> Mats: {4}",
                    r.gameObject.name, r.gameObject.activeInHierarchy, LayerMask.LayerToName(r.gameObject.layer), r.enabled, matInfo));
            }
        }
        lines.Add("Total broken renderers: " + brokenRends);
        lines.Add("=== SAMPLE RENDERERS ===");
        for (int i = 0; i < rends.Length; i++)
        {
            var r = rends[i];
            string texList = "";
            if (r.sharedMaterials != null)
            {
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null)
                    {
                        string mainTex = m.mainTexture != null ? m.mainTexture.name : "null_tex";
                        texList += string.Format("[mat:{0}, shader:{1}, mainTex:{2}] ", m.name, m.shader != null ? m.shader.name : "null", mainTex);
                    }
                }
            }
            lines.Add(string.Format("Rend[{0}] '{1}': {2}", i, r.gameObject.name, texList));
        }

        File.WriteAllLines("Temp/live_scene_dump.txt", lines.ToArray());
        Debug.Log("Live scene inspection written to Temp/live_scene_dump.txt");
    }

    public static void ClickOk()
    {
        Debug.Log("[BuildShaderBundle] Looking for OK button to click...");
        GameObject[] all = Object.FindObjectsOfType<GameObject>();
        bool clicked = false;
        var dlgNotice = Object.FindObjectOfType<DlgNotice>();
        if (dlgNotice != null && dlgNotice.gameObject.activeInHierarchy)
        {
            Debug.Log("[BuildShaderBundle] Found DlgNotice, calling SendMessage('OnClick')");
            dlgNotice.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
            return;
        }
        var gameNotice = Object.FindObjectOfType<DlgGameNotice>();
        if (gameNotice != null && gameNotice.gameObject.activeInHierarchy)
        {
            Debug.Log("[BuildShaderBundle] Found DlgGameNotice, dismissing it");
            gameNotice.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
            return;
        }
        foreach (var go in all)
        {
            if (go.activeInHierarchy && (go.name.Equals("OK", System.StringComparison.OrdinalIgnoreCase) || 
                                         go.name.Contains("Btn_OK") || go.name.Contains("Button_OK") ||
                                         go.name.Contains("btn_ok") || go.name.Contains("BtnOk")))
            {
                Debug.Log("[BuildShaderBundle] Found OK button: " + go.name + ", calling SendMessage('OnClick')");
                go.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
                clicked = true;
                break;
            }
        }
        if (!clicked)
        {
            foreach (var go in all)
            {
                if (go.activeInHierarchy && go.name.ToLower().Contains("ok"))
                {
                    Debug.Log("[BuildShaderBundle] Found candidate: " + go.name + ", sending OnClick");
                    go.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
                    clicked = true;
                    break;
                }
            }
        }
    }

    public static void FixAllLive()
    {
        int count = 0;
        if (RenderSettings.skybox != null)
        {
            if (UEEngine.UEGameObjectUtil.FixMaterialShader(RenderSettings.skybox))
            {
                count++;
                Debug.Log("[FixAllLive] Fixed RenderSettings.skybox!");
            }
        }
        Renderer[] rends = Object.FindObjectsOfType<Renderer>();
        foreach (var r in rends)
        {
            if (r != null)
            {
                Material[] mats = r.sharedMaterials;
                if (mats != null)
                {
                    bool changed = false;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        if (mats[i] != null && UEEngine.UEGameObjectUtil.FixMaterialShader(mats[i]))
                        {
                            changed = true;
                            count++;
                        }
                    }
                    if (changed) r.sharedMaterials = mats;
                }
            }
        }
        Camera[] cams = Camera.allCameras;
        foreach (var c in cams)
        {
            Skybox sb = c.GetComponent<Skybox>();
            if (sb != null && sb.material != null)
            {
                if (UEEngine.UEGameObjectUtil.FixMaterialShader(sb.material)) count++;
            }
            if (c.clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox == null && (sb == null || sb.material == null))
            {
                c.clearFlags = CameraClearFlags.SolidColor;
                c.backgroundColor = new Color(0.1f, 0.1f, 0.15f, 1f);
                Debug.Log("[FixAllLive] Camera " + c.name + " clearFlags changed from Skybox to SolidColor dark.");
            }
        }
        Debug.Log("[FixAllLive] Fixed " + count + " materials across scene.");
    }

    public static string ResolveScenePath(string map)
    {
        string p = "Assets/BundleResources/MapRes/" + map + "/" + map + ".unity";
        if (File.Exists(p)) return p;
        return "Assets/Resources/MapRes/" + map + "/" + map + ".unity";
    }

    public static void InspectWaterScenes()
    {
        List<string> report = new List<string>();
        report.Add("=== WATER INSPECTION START ===");

        string[] mapScenes = new string[]
        {
            ResolveScenePath("J6"),
            ResolveScenePath("J7"),
            ResolveScenePath("J8"),
            ResolveScenePath("J18")
        };

        foreach (string scenePath in mapScenes)
        {
            if (!File.Exists(scenePath))
            {
                report.Add("Scene NOT FOUND: " + scenePath);
                continue;
            }

            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath, UnityEditor.SceneManagement.OpenSceneMode.Single);
            report.Add(string.Format("--- Scene: {0} ---", scenePath));

            GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
            int waterCount = 0;
            foreach (var go in allObjects)
            {
                if (go.name.Contains("Water"))
                {
                    waterCount++;
                    Renderer rend = go.GetComponent<Renderer>();
                    UEWater waterComp = go.GetComponent<UEWater>();
                    string compInfo = string.Format("WaterObj: '{0}' (active={1}, layer={2}) | UEWater={3} (mode={4})",
                        go.name, go.activeInHierarchy, go.layer, waterComp != null, waterComp != null ? waterComp.m_WaterMode.ToString() : "None");
                    report.Add(compInfo);

                    if (rend != null)
                    {
                        report.Add(string.Format("  Renderer: enabled={0}, matCount={1}", rend.enabled, rend.sharedMaterials != null ? rend.sharedMaterials.Length : 0));
                        if (rend.sharedMaterials != null)
                        {
                            foreach (var mat in rend.sharedMaterials)
                            {
                                if (mat == null)
                                {
                                    report.Add("    Material: NULL");
                                    continue;
                                }

                                string shaderName = mat.shader != null ? mat.shader.name : "NULL";
                                bool supported = mat.shader != null && mat.shader.isSupported;
                                Color hCol = mat.HasProperty("_HorizonColor") ? mat.GetColor("_HorizonColor") : Color.black;
                                Texture bump = mat.HasProperty("_BumpMap") ? mat.GetTexture("_BumpMap") : null;
                                Texture cube = mat.HasProperty("_ReflectiveColorCube") ? mat.GetTexture("_ReflectiveColorCube") : null;
                                Texture refl = mat.HasProperty("_ReflectionTex") ? mat.GetTexture("_ReflectionTex") : null;

                                report.Add(string.Format("    Material: '{0}' | Shader: '{1}' (supported={2})", mat.name, shaderName, supported));
                                report.Add(string.Format("      _HorizonColor: {0} (alpha={1})", hCol, hCol.a));
                                report.Add(string.Format("      _BumpMap: {0}", bump != null ? bump.name : "null"));
                                report.Add(string.Format("      _ReflectiveColorCube: {0}", cube != null ? cube.name : "null"));
                                report.Add(string.Format("      _ReflectionTex: {0}", refl != null ? refl.name : "null"));
                                report.Add(string.Format("      renderQueue: {0}", mat.renderQueue));
                            }
                        }
                    }
                    else
                    {
                        report.Add("  No Renderer attached!");
                    }
                }
            }

            if (waterCount == 0)
            {
                report.Add("  No objects with 'Water' in name found in scene!");
            }
        }

        string outPath = "Temp/water_inspection.txt";
        File.WriteAllLines(outPath, report.ToArray());
        Debug.Log("Water inspection finished, report written to " + outPath);
    }

    public static void InspectSkyScenes()
    {
        List<string> report = new List<string>();
        report.Add("=== SKY SCENES INSPECTION ===");

        string[] mapScenes = new string[]
        {
            ResolveScenePath("J5"),
            ResolveScenePath("J9"),
            ResolveScenePath("J10"),
            ResolveScenePath("J11")
        };

        foreach (string scenePath in mapScenes)
        {
            if (!File.Exists(scenePath))
            {
                report.Add("Scene NOT FOUND: " + scenePath);
                continue;
            }

            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath, UnityEditor.SceneManagement.OpenSceneMode.Single);
            report.Add(string.Format("\n=========================================="));
            report.Add(string.Format("=== SCENE: {0} ===", scenePath));
            report.Add(string.Format("=========================================="));

            // RenderSettings
            report.Add(string.Format("RenderSettings: fog={0}, fogMode={1}, fogColor={2}, fogDensity={3}, fogStart={4}, fogEnd={5}",
                RenderSettings.fog, RenderSettings.fogMode, RenderSettings.fogColor, RenderSettings.fogDensity, RenderSettings.fogStartDistance, RenderSettings.fogEndDistance));
            report.Add(string.Format("RenderSettings: skybox={0}, ambientMode={1}, ambientLight={2}",
                RenderSettings.skybox != null ? RenderSettings.skybox.name : "null", RenderSettings.ambientMode, RenderSettings.ambientLight));

            // Cameras
            Camera[] cams = Object.FindObjectsOfType<Camera>();
            report.Add(string.Format("Cameras found: {0}", cams.Length));
            foreach (var c in cams)
            {
                report.Add(string.Format("  Camera: '{0}' (active={1}, enabled={2}, clearFlags={3}, bg={4}, near={5}, far={6}, cullingMask={7}, depth={8})",
                    c.name, c.gameObject.activeInHierarchy, c.enabled, c.clearFlags, c.backgroundColor, c.nearClipPlane, c.farClipPlane, c.cullingMask, c.depth));
            }

            // Find all potential sky objects or background objects
            GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
            int skyObjCount = 0;
            foreach (var go in allObjects)
            {
                string lowerName = go.name.ToLower();
                bool isSkyCandidate = lowerName.Contains("sky") || lowerName.Contains("surround") || lowerName.Contains("cap") ||
                                      lowerName.Contains("cloud") || lowerName.Contains("dome") || lowerName.Contains("sphere") ||
                                      lowerName.Contains("fog");

                Renderer rend = go.GetComponent<Renderer>();
                if (rend != null && rend.sharedMaterial != null)
                {
                    string sName = rend.sharedMaterial.shader != null ? rend.sharedMaterial.shader.name.ToLower() : "";
                    if (sName.Contains("sky") || rend.sharedMaterial.renderQueue < 2000)
                    {
                        isSkyCandidate = true;
                    }
                }

                if (isSkyCandidate)
                {
                    skyObjCount++;
                    Transform t = go.transform;
                    string path = go.name;
                    Transform p = t.parent;
                    while (p != null) { path = p.name + "/" + path; p = p.parent; }

                    report.Add(string.Format("\nObj: '{0}' (active={1}, layer={2})", path, go.activeInHierarchy, LayerMask.LayerToName(go.layer)));
                    report.Add(string.Format("  Transform: pos={0}, rot={1}, scale={2}", t.position, t.eulerAngles, t.lossyScale));

                    MeshFilter mf = go.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null)
                    {
                        Mesh m = mf.sharedMesh;
                        Color32[] cols = m.colors32;
                        string colInfo = "none";
                        if (cols != null && cols.Length > 0)
                        {
                            byte minA = 255, maxA = 0, minR = 255, maxR = 0;
                            for (int ci = 0; ci < cols.Length; ci++)
                            {
                                if (cols[ci].a < minA) minA = cols[ci].a;
                                if (cols[ci].a > maxA) maxA = cols[ci].a;
                                if (cols[ci].r < minR) minR = cols[ci].r;
                                if (cols[ci].r > maxR) maxR = cols[ci].r;
                            }
                            colInfo = string.Format("count={0}, minA={1}, maxA={2}, minR={3}, maxR={4}", cols.Length, minA, maxA, minR, maxR);
                            for (int vi = 0; vi < m.vertexCount; vi++)
                            {
                                colInfo += string.Format("\n    V[{0}]: pos={1}, a={2}, r={3}", vi, m.vertices[vi], cols[vi].a, cols[vi].r);
                            }
                        }
                        report.Add(string.Format("  Mesh: '{0}' (verts={1}, tris={2}, bounds={3}, vCols=[{4}])",
                            m.name, m.vertexCount, m.triangles.Length / 3, m.bounds, colInfo));
                    }

                    if (rend != null)
                    {
                        report.Add(string.Format("  Renderer: enabled={0}, bounds={1}", rend.enabled, rend.bounds));
                        if (rend.sharedMaterials != null)
                        {
                            for (int mi = 0; mi < rend.sharedMaterials.Length; mi++)
                            {
                                Material mat = rend.sharedMaterials[mi];
                                if (mat == null)
                                {
                                    report.Add(string.Format("    Mat[{0}]: NULL", mi));
                                    continue;
                                }

                                string shaderName = mat.shader != null ? mat.shader.name : "NULL";
                                string matAsset = AssetDatabase.GetAssetPath(mat);
                                report.Add(string.Format("    Mat[{0}]: '{1}' (path='{2}', shader='{3}', RQ={4})",
                                    mi, mat.name, matAsset, shaderName, mat.renderQueue));

                                string[] texProps = new string[] { "_MainTex", "_ChangeTex", "_Texture01", "_Texture02", "_BumpMap", "_Mask", "_AlphaTex" };
                                foreach (var tp in texProps)
                                {
                                    if (mat.HasProperty(tp))
                                    {
                                        Texture tex = mat.GetTexture(tp);
                                        if (tex != null)
                                        {
                                            Texture2D t2d = tex as Texture2D;
                                            report.Add(string.Format("      Tex {0}: '{1}' ({2}x{3}, fmt={4}, wrap={5}, filter={6})",
                                                tp, tex.name, tex.width, tex.height, t2d != null ? t2d.format.ToString() : "?", tex.wrapMode, tex.filterMode));
                                        }
                                        else
                                        {
                                            report.Add(string.Format("      Tex {0}: NULL", tp));
                                        }
                                    }
                                }

                                string[] fltProps = new string[] { "_blendFactor", "_Blend", "_ScrollX", "_ScrollY", "_Cutoff" };
                                foreach (var fp in fltProps)
                                {
                                    if (mat.HasProperty(fp))
                                    {
                                        report.Add(string.Format("      Float {0}: {1}", fp, mat.GetFloat(fp)));
                                    }
                                }

                                string[] colProps = new string[] { "_Color", "_TintColor", "_fogColor" };
                                foreach (var cp in colProps)
                                {
                                    if (mat.HasProperty(cp))
                                    {
                                        report.Add(string.Format("      Color {0}: {1}", cp, mat.GetColor(cp)));
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // For J11, also list ALL renderers to see what could be the grey texture occluding the sky!
            if (scenePath.Contains("J11"))
            {
                report.Add("\n--- J11 ALL RENDERERS SUMMARY ---");
                Renderer[] allRends = Object.FindObjectsOfType<Renderer>();
                report.Add(string.Format("Total renderers in J11: {0}", allRends.Length));
                foreach (var r in allRends)
                {
                    string mInfo = "";
                    if (r.sharedMaterials != null)
                    {
                        foreach (var m in r.sharedMaterials)
                        {
                            if (m != null)
                            {
                                mInfo += string.Format("[{0} | s:{1} | RQ:{2}] ", m.name, m.shader != null ? m.shader.name : "null", m.renderQueue);
                            }
                        }
                    }
                    report.Add(string.Format("  Rend: '{0}' (active={1}, layer={2}, bounds={3}) -> {4}",
                        r.gameObject.name, r.gameObject.activeInHierarchy, LayerMask.LayerToName(r.gameObject.layer), r.bounds, mInfo));
                }
            }
        }

        // SCAN ALL MATERIALS IN ASSETS FOR SKY SHADERS
        report.Add("\n=== SCANNING ALL ASSETS/MATERIAL FOR SKY SHADERS ===");
        string[] allMats = Directory.GetFiles("Assets", "*.mat", SearchOption.AllDirectories);
        foreach (var mf in allMats)
        {
            string p = mf.Replace('\\', '/');
            Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null || m.shader == null) continue;
            if (m.shader.name.ToLower().Contains("sky"))
            {
                Vector2 scale = m.GetTextureScale("_MainTex");
                Vector2 offset = m.GetTextureOffset("_MainTex");
                report.Add(string.Format("SKY MAT: '{0}' (shader: {1}) -> Scale: {2}, Offset: {3}", p, m.shader.name, scale, offset));
            }
        }

        string outPath = "Temp/sky_inspection.txt";
        File.WriteAllLines(outPath, report.ToArray());
        Debug.Log("Sky inspection finished, report written to " + outPath);
    }

    public static void FixSkyMaterials()
    {
        List<string> logs = new List<string>();
        logs.Add("=== FIXING SKY MATERIALS ===");
        string[] allMats = Directory.GetFiles("Assets", "*.mat", SearchOption.AllDirectories);
        int fixedCount = 0;
        foreach (var mf in allMats)
        {
            string p = mf.Replace('\\', '/');
            Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null || m.shader == null) continue;
            if (m.shader.name.ToLower().Contains("sky"))
            {
                bool modified = false;
                Vector2 scale = m.GetTextureScale("_MainTex");
                Vector2 offset = m.GetTextureOffset("_MainTex");
                if (scale.x == 0f || scale.y == 0f)
                {
                    m.SetTextureScale("_MainTex", Vector2.one);
                    modified = true;
                }
                if (offset.x == 1f || offset.y == 1f)
                {
                    m.SetTextureOffset("_MainTex", Vector2.zero);
                    modified = true;
                }
                if (modified)
                {
                    EditorUtility.SetDirty(m);
                    fixedCount++;
                    logs.Add(string.Format("Fixed '{0}': oldScale={1}, oldOffset={2} -> newScale={3}, newOffset={4}",
                        p, scale, offset, m.GetTextureScale("_MainTex"), m.GetTextureOffset("_MainTex")));
                }
            }
        }
        AssetDatabase.SaveAssets();
        logs.Add("Total materials fixed: " + fixedCount);
        File.WriteAllLines("Temp/fix_sky_materials.log", logs.ToArray());
        Debug.Log("Fixed " + fixedCount + " sky materials.");
    }
}







